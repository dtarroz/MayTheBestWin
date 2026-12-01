using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Mirror;

public class GamingManager : NetworkBehaviour
{
    public MenuManager menuManager;
    public int distanceRayCastMax = 500;

    [SyncVar]
    public bool inGame;
    [SyncVar(hook = "OnChangeMaps")]
    public string maps;
    [SyncVar(hook = "OnChangeTimeMatch")]
    public string timeMatch;
    [SyncVar(hook = "OnChangeNumberFrags")]
    public string fragsMatch;

    private readonly PlayerDataList playersData = new PlayerDataList();
    private List<PlayerInfo> playersInfo = new List<PlayerInfo>();
    List<GameObject> respawn = new List<GameObject>();
    private GameObject playerLocal;
    PlayerController playerControllerLocal;
    private GameObject gameMaps;

    /// <summary>
    /// Reset des données du GamingManager
    /// </summary>
    public void ResetData()
    {
        playerLocal = null;
        playerControllerLocal = null;
    }

    /// <summary>
    /// Initialisation
    /// </summary>
    void Start()
    {
        playersData.Callback = OnChangePlayersData;
    }

    /// <summary>
    /// Mise à jour du GUI
    /// </summary>
    private void OnGUI()
    {
        if (menuManager.HUD.activeSelf)
        {
            int maxNbFrags = playersData.Max(p => p.NbFrags);
            PlayerData playerDataLocal = playersData.Where(p => p.ID == playerControllerLocal.ID).First();
            int rang = playerDataLocal.Ranking;
            int nbFrags = playerDataLocal.NbFrags;

            // Frags Maxi
            Vector2 sizeText = GUILabel(10, 10, maxNbFrags.ToString(), 23, Color.yellow);
            GUILabel(10 + sizeText.x, 10, "/" + fragsMatch, 14, Color.yellow, TextAnchor.LowerRight, sizeText.y);

            // Temps
            GUILabel(0, 10, "20:00", 23, Color.white, TextAnchor.MiddleCenter, null, Screen.width);

            // Frags Joueur
            sizeText = GUILabel(10, Screen.height - 10 - sizeText.y, nbFrags.ToString(), 23);

            // Rang joueur
            sizeText = GUILabel(10, Screen.height - (5 + sizeText.y) * 2, rang.ToString(), 23);
            GUILabel(10 + sizeText.x, Screen.height - (5 + sizeText.y) * 2, "/" + playersData.Count, 14, Color.white, TextAnchor.LowerRight, sizeText.y);

            // La vie
            GUILabel(0, Screen.height - 10 - (5 + sizeText.y), playerControllerLocal.health.ToString(), 23, Color.white, TextAnchor.MiddleCenter, null, Screen.width);
        }
    }

    /// <summary>
    /// Initialisation du Serveur de la partie
    /// </summary>
    public void InitServer()
    {
        // La liste des cartes
        menuManager.menuCreate_Create_Maps.ClearOptions();
        List<Dropdown.OptionData> listMaps = new List<Dropdown.OptionData>();
        listMaps.Add(new Dropdown.OptionData("Arena"));
        menuManager.menuCreate_Create_Maps.AddOptions(listMaps);

        playersData.Clear();
        inGame = false;
        maps = "Arena";
        timeMatch = "20";
        fragsMatch = "100";
        menuManager.menuCreate_Create_TimeMatch.text = timeMatch;
        menuManager.menuCreate_Create_NumberFrags.text = fragsMatch;
    }

    /// <summary>
    /// Renseigne le GameObject du player local
    /// </summary>
    /// <param name="_playerLocal">Le joueur local</param>
    public void SetPlayerLocal(GameObject _playerLocal)
    {
        playerLocal = _playerLocal;
        playerControllerLocal = playerLocal.GetComponent<PlayerController>();

        // Mise à jour des options sur le joueur local
        UpdateOptions();
    }

    /// <summary>
    /// Ajout d'un joueur dans la partie
    /// </summary>
    /// <param name="id">L'identifiant unique</param>
    /// <param name="name">Le nom</param>
    /// <param name="isHost">Indicateur si c'est l'Hote</param>
    public void AddPlayer(string id, string name, bool isHost)
    {
        playersData.Add(new PlayerData() { ID = id, Name = name, IsHost = isHost });
    }

    /// <summary>
    /// Enleve un joueur dans la partie
    /// </summary>
    /// <param name="id">L'identifiant unique du joueur</param>
    public void RemovePlayer(string id)
    {
        var players = playersData.Where(p => p.ID == id);
        if (players.Count() > 0)
            playersData.Remove(players.First());
    }

    /// <summary>
    /// Mise à jour des options
    /// </summary>
    public void UpdateOptions()
    {
        if (playerControllerLocal != null)
            this.playerControllerLocal.UpdateOptions();
    }

    /// <summary>
    /// Intialise la partie
    /// </summary>
    [Command]
    public void CmdInitGame()
    {
        playersInfo.Clear();
        respawn.Clear();
        inGame = true;

        // Charge le terrain
        gameMaps = GameObject.Instantiate(Resources.Load("Terrain/" + maps)) as GameObject;
        NetworkServer.Spawn(gameMaps);

        // Initialise les données des joueurs
        int position = 1;
        for (int i = 0; i < playersData.Count; ++i)
        {
            PlayerData plData = playersData[i];
            plData.Ranking = 1;
            plData.Position = position++;
            plData.NbFrags = 0;
            plData.NbDeaths = 0;
            playersData[i] = plData;
        }

        // Initialise la vie des joueurs et le placement
        GameObject[] playersGO = GameObject.FindGameObjectsWithTag("Player");
        foreach (var pGO in playersGO)
        {
            PlayerController pc = pGO.GetComponent<PlayerController>();
            pc.health = 1;
            pc.RpcSetRanking(1);

            playersInfo.Add(new PlayerInfo() { ID = pc.ID, playerController = pc });

            // Positionne le joueur
            Respawn(pc);
        }
    }

    /// <summary>
    /// Lancement de la partie sur tous les joueurs
    /// </summary>
    [ClientRpc]
    public void RpcStartGame()
    {
        playerControllerLocal.EnabledCamera(true);
        playerControllerLocal.EnabledMovement(true);

        menuManager.ClearMenu();
        menuManager.ShowHUD();
        menuManager.EnabledMainCamera(false);
    }

    /// <summary>
    /// Un joueur tire
    /// </summary>
    /// <param name="ID">Identifiant de celui qui à tiré</param>
    /// <param name="originCamera">l'origine du tir (vue de la camera)</param>
    /// <param name="direction">la direction du tir</param>
    /// <param name="originGun">l'origine du tir (vue de l'arme)</param>
    public void PlayerShoot(string ID, Vector3 originCamera, Vector3 direction, Vector3 originGun)
    {
        PlayerController pcTarget = null;
        Vector3 origin = originCamera;
        bool hitOK = false;
        RaycastHit hit;

        // Vérification sur le serveur que le joueur qui a tiré à toucher un autre joueur
        // Test s'il tire sur lui même (cas où la position n'est pas à jour sur le serveur)
        do
        {
            Ray ray = new Ray(origin, direction);
            pcTarget = null;
            hitOK = Physics.Raycast(ray, out hit, distanceRayCastMax);
            if (hitOK)
            {
                pcTarget = hit.collider.GetComponentInParent<PlayerController>();
                origin = origin + direction;
            }
        } while (pcTarget != null && pcTarget.ID == ID);

        // Animation du tir pour les autre joueurs
        RpcShowTrailBullet(ID, originGun, (hitOK ? hit.point : Vector3.zero), direction, hitOK && pcTarget == null);

        // Son pour le blessé et son pour valider le tir
        if (pcTarget != null)
        {
            playersInfo.Where(p => p.ID == pcTarget.ID).First().playerController.RpcSoundHurt();
            playersInfo.Where(p => p.ID == ID).First().playerController.RpcSoundShootOK();
        }

        // Si le joueur a touché un autre joueur et qu'il a de la vie (je vais ce test dans le cas où le joueur vient de mourir et on lui tire dessus)
        if (pcTarget != null && pcTarget.health > 0)
        {
            lock ("UPDATE RANKING")
            {
                pcTarget.health--;

                // Si la cible n'a plus de vie
                if (pcTarget.health <= 0)
                {
                    PlayerData pdTemp;
                    int pdIndex;

                    // +1 frags à celui qui tire
                    pdTemp = playersData.Where(p => p.ID == ID).First();
                    pdIndex = playersData.IndexOf(pdTemp);
                    pdTemp.NbFrags++;
                    playersData[pdIndex] = pdTemp;

                    // +1 deaths à celui qui meurt
                    pdTemp = playersData.Where(p => p.ID == pcTarget.ID).First();
                    pdIndex = playersData.IndexOf(pdTemp);
                    pdTemp.NbDeaths++;
                    playersData[pdIndex] = pdTemp;

                    // On parcours chaque joueur dans l'ordre de leur nombre de frags suivie par leur position
                    int rang = 1;
                    int nbFrags = -1;
                    int position = 1;
                    foreach (string id in playersData.OrderByDescending(p => p.NbFrags).ThenBy(p => p.Position).Select(p => p.ID))
                    {
                        pdTemp = playersData.Where(p => p.ID == id).First();
                        pdIndex = playersData.IndexOf(pdTemp);

                        if (nbFrags == -1)
                            nbFrags = pdTemp.NbFrags;

                        pdTemp.Position = position++;

                        if (nbFrags != pdTemp.NbFrags)
                        {
                            rang++;
                            nbFrags = pdTemp.NbFrags;
                            pdTemp.Ranking = rang;
                        }
                        pdTemp.Ranking = rang;

                        // Changement de la couleur du joueur
                        if (playersData[pdIndex].Ranking != pdTemp.Ranking)
                            playersInfo.Where(p => p.ID == pdTemp.ID).First().playerController.RpcSetRanking(pdTemp.Ranking);

                        if (playersData[pdIndex].Position != pdTemp.Position || playersData[pdIndex].Ranking != pdTemp.Ranking)
                            playersData[pdIndex] = pdTemp;
                    }

                    // Mise à jour de la vie du joueur qui vient de mourir en fonction de son ranking
                    pcTarget.health = playersData.Where(p => p.ID == pcTarget.ID).First().Ranking;

                    // Respawn du joueur qui vient de mourir
                    Respawn(pcTarget);
                }
            }
        }
    }

    /// <summary>
    /// Rafraichir le menu Create join
    /// </summary>
    private void RefreshMenuCreateJoin()
    {
        OnChangeMaps(maps, maps);
        OnChangeTimeMatch(timeMatch, timeMatch);
        OnChangeNumberFrags(fragsMatch, fragsMatch);
    }

    /// <summary>
    /// Lors d'un changement de la variable maps
    /// </summary>
    /// <param name="mp">La nouvelle valeur</param>
    private void OnChangeMaps(string oldValue, string newValue)
    {
        menuManager.menuCreate_Join_Maps.text = newValue;
    }

    /// <summary>
    /// Lors d'un changement de la variable timeMatch
    /// </summary>
    /// <param name="oldValue">Ancienne valeur</param>
    /// <param name="newValue">Nouvelle valeur</param>
    private void OnChangeTimeMatch(string oldValue, string newValue)
    {
        menuManager.menuCreate_Join_TimeMatch.text = newValue;
    }

    /// <summary>
    /// Lors d'un changement de la variable fragsMatch
    /// </summary>
    /// <param name="oldValue">Ancienne valeur</param>
    /// <param name="newValue">Nouvelle valeur</param>
    private void OnChangeNumberFrags(string oldValue, string newValue)
    {
        menuManager.menuCreate_Join_NumberFrags.text = newValue;
    }

    /// <summary>
    /// Mise à jour des données des joueurs en ligne
    /// </summary>
    /// <param name="op"></param>
    /// <param name="itemIndex"></param>
    private void OnChangePlayersData(SyncList<PlayerData>.Operation op, int index, PlayerData oldItem, PlayerData newItem)
    {
        // Mise à jour de la liste des joueurs dans le menu Create Join, si on ajout ou enleve un joueur dans la partie
        if (op == SyncList<PlayerData>.Operation.OP_ADD || op == SyncList<PlayerData>.Operation.OP_REMOVEAT)
        {
            menuManager.menuCreate_LabelPlayers.text = "Joueurs connectés " + playersData.Count + "/9";

            string players = "";
            foreach (var player in playersData)
            {
                players += (player.ID == playerControllerLocal.ID ? "<color=#FF8C00>" : "") + player.Name + (player.IsHost ? " (Hôte)" : "") + (player.ID == playerControllerLocal.ID ? "</color>" : "") + "\n";
            }

            menuManager.menuCreate_Players.text = players;
        }

        // Si on vient d'ajouter le joueur local
        if (op == SyncList<PlayerData>.Operation.OP_ADD && playersData[index].ID == playerControllerLocal.ID)
        {
            // On vient d'ajouter le joueur local et je ne suis pas le serveur, on affiche l'écran en attente de partie
            if (!isServer)
            {
                RefreshMenuCreateJoin();
                menuManager.ShowMenuCreateOrJoin(false);
            }
        }

        // Mise à jour des scores
        if (op == SyncList<PlayerData>.Operation.OP_SET)
        {
            string players = "";
            string frags = "";
            string deaths = "";
            foreach (var player in playersData.OrderBy(p => p.Position))
            {
                players += (player.ID == playerControllerLocal.ID ? "<color=#FF8C00>" : "") + player.Name + (player.IsHost ? " (Hôte)" : "") + (player.ID == playerControllerLocal.ID ? "</color>" : "") + "\n";
                frags += (player.ID == playerControllerLocal.ID ? "<color=#FF8C00>" : "") + player.NbFrags + (player.ID == playerControllerLocal.ID ? "</color>" : "") + "\n";
                deaths += (player.ID == playerControllerLocal.ID ? "<color=#FF8C00>" : "") + player.NbDeaths + (player.ID == playerControllerLocal.ID ? "</color>" : "") + "\n";
            }

            menuManager.score_Players.text = players;
            menuManager.score_Frags.text = frags;
            menuManager.score_Deaths.text = deaths;
        }
    }

    /// <summary>
    /// Tire une balle visuel (vers un point ou une direction) sur tout les clients sauf le tireur
    /// </summary>
    /// <param name="idShooter">identifiant du shooter</param>
    /// <param name="origin">point d'origine du tir</param>
    /// <param name="target">point de la cible</param>
    /// <param name="direction">direction</param>
    /// <param name="soundAtImpact">true si on doit avoir un son à l'impact (target)</param>
    [ClientRpc]
    private void RpcShowTrailBullet(string idShooter, Vector3 origin, Vector3 target, Vector3 direction, bool soundAtImpact)
    {
        if (playerControllerLocal.ID != idShooter)
            playerControllerLocal.AnimationBullet(origin, target, direction, true, soundAtImpact);
    }

    /// <summary>
    /// Positionne le joueur aléatoirement sur la carte
    /// </summary>
    /// <param name="pc">PlayerController du joueur</param>
    private void Respawn(PlayerController pc)
    {
        // Dans le cas où on a plus de placement, on recommence le placement à zéro
        if (respawn.Count == 0)
            respawn.AddRange(GameObject.FindGameObjectsWithTag("Respawn").ToList());

        GameObject spawn = respawn[Random.Range(0, respawn.Count)];
        respawn.Remove(spawn);

        // Positionne le joueur
        pc.RpcRespawn(spawn.transform.position, spawn.transform.rotation);
    }

    /// <summary>
    /// Affiche un texte sur le GUI et retourne sa dimension
    /// </summary>
    /// <param name="x">Position X</param>
    /// <param name="y">Position Y</param>
    /// <param name="text">Le texte à afficher</param>
    /// <param name="defaultFontSize">La font par défaut pour une hauteur de screen de 480px</param>
    /// <param name="textColor">Couleur du texte</param>
    /// <param name="textAnchor">Postion du text dans le cadre</param>
    /// <param name="height">Force la hauteur</param>
    /// <param name="width">Force la largeur</param>
    /// <returns>Les dimensions du texte</returns>
    private Vector2 GUILabel(float x, float y, string text, float defaultFontSize, Color? textColor = null, TextAnchor? textAnchor = null, float? height = null, float? width = null)
    {
        float defaultResolutionHeight = 480; // assume that you designed all your GUIs using 480p height...

        GUIStyle guiStyle = new GUIStyle();
        guiStyle.normal.textColor = textColor ?? Color.white;
        if (textAnchor != null)
            guiStyle.alignment = textAnchor.Value;
        guiStyle.fontSize = (int)(Screen.height / defaultResolutionHeight * defaultFontSize);

        Vector2 sizeText = guiStyle.CalcSize(new GUIContent(text));

        GUI.Label(new Rect(x, y, (width == null ? sizeText.x : width.Value), (height == null ? sizeText.y : height.Value)), text, guiStyle);

        return sizeText;
    }
}
