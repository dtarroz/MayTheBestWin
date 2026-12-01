using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.Networking; // UnityWebRequest (WWW a été supprimé dans Unity 2020+)
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Camera mainCamera;

    public NetworkManager networkmanager;
    public GamingManager gamingManager;

    public GameObject titre;
    public GameObject menuMain;
    public GameObject menuCreate;
    public GameObject menuJoin;
    public GameObject menuOptions;
    public GameObject HUD;
    public GameObject Score;

    public GameObject menuCreate_Create;
    public GameObject menuCreate_Join;

    public Text menuCreate_IPServeur;
    public Text menuCreate_LabelPlayers;
    public Text menuCreate_Players;
    public Dropdown menuCreate_Create_Maps;
    public InputField menuCreate_Create_TimeMatch;
    public InputField menuCreate_Create_NumberFrags;
    public Text menuCreate_Join_Maps;
    public Text menuCreate_Join_TimeMatch;
    public Text menuCreate_Join_NumberFrags;

    public Text hudTarget;

    public Text score_Players;
    public Text score_Frags;
    public Text score_Deaths;

    public InputField menuJoin_IPServeur;

    public InputField menuOptions_NomJoueur;
    public Slider menuOptions_Volume;

    /// <summary>
    /// Option : Nom du Joueur
    /// </summary>
    public string Option_PlayerName
    {
        get { return PlayerPrefs.GetString("NomJoueur", "Joueur"); }
        set {
            if (string.IsNullOrEmpty(value))
                value = "Joueur";

            PlayerPrefs.SetString("NomJoueur", value);
        }
    }

    /// <summary>
    /// Option : Volume
    /// </summary>
    public float Option_Volume
    {
        get { return PlayerPrefs.GetFloat("Volume", 1f); }
        set { PlayerPrefs.SetFloat("Volume", value); }
    }

    /// <summary>
    /// Initialisation
    /// </summary>
    void Start()
    {
        EnabledMainCamera(true);

        // Menu Général au démarrage de l'application
        ShowMenuMain();
    }

    /// <summary>
    /// Active ou désactive la Main Camera
    /// </summary>
    /// <param name="enabled">true pour activer, sinon false</param>
    public void EnabledMainCamera(bool enabled)
    {
        mainCamera.enabled = enabled;
    }

    /// <summary>
    /// Affiche le menu général
    /// </summary>
    public void ShowMenuMain()
    {
        gamingManager.ResetData();

        ClearMenu();
        titre.SetActive(true);
        menuMain.SetActive(true);
    }

    /// <summary>
    /// Affiche le menu Créer
    /// </summary>
    /// <param name="server">true si c'est une création d'une partie, sinon false pour un client</param>
    public void ShowMenuCreateOrJoin(bool create)
    {
        ClearMenu();
        titre.SetActive(true);

        // Affiche les composants pour la création ou les composants pour la consultation
        menuCreate_Create.SetActive(create);
        menuCreate_Join.SetActive(!create);

        if (create)
        {
            // Récupération de l'IP public
            ShowIPServer();

            // Initialisation des variables de la partie
            gamingManager.InitServer();

            // Lancement du Serveur/Client
            networkmanager.StartHost();

            // Si pas de Serveur actif, on retourne sur le menu général
            if (!NetworkServer.active)
            {
                ShowMenuMain();
                return;
            }
        }

        menuCreate.SetActive(true);
    }

    /// <summary>
    /// Affiche le menu Rejoindre
    /// </summary>
    public void ShowMenuJoin()
    {
        // Lecture de l'ancienne IP Serveur
        menuJoin_IPServeur.text = PlayerPrefs.GetString("IPServeur", "");

        ClearMenu();
        titre.SetActive(true);
        menuJoin.SetActive(true);
    }

    /// <summary>
    /// Affiche le menu options
    /// </summary>
    public void ShowMenuOptions()
    {
        // Lecture des options
        menuOptions_NomJoueur.text = Option_PlayerName;
        menuOptions_Volume.value = Option_Volume;

        ClearMenu();
        titre.SetActive(true);
        menuOptions.SetActive(true);
    }

    /// <summary>
    /// Affiche le HUD
    /// </summary>
    public void ShowHUD()
    {
        ClearMenu();
        HUD.SetActive(true);
    }

    /// <summary>
    /// Affiche le Score
    /// </summary>
    public void ShowScore()
    {
        ClearMenu();
        Score.SetActive(true);
    }

    /// <summary>
    /// Sauvegarde des options
    /// </summary>
    public void SaveOptions()
    {
        Option_PlayerName = menuOptions_NomJoueur.text;
        Option_Volume = menuOptions_Volume.value;

        gamingManager.UpdateOptions();
    }

    /// <summary>
    /// Connexion vers l'hote
    /// </summary>
    public void ClientConnection()
    {
        // Sauvegarde de l'IP renseigné
        PlayerPrefs.SetString("IPServeur", menuJoin_IPServeur.text);

        // Vide les textes de menu qui seront mis à jour par le serveur après
        ClearMenuCreateJoin();

        menuCreate_IPServeur.text = menuJoin_IPServeur.text;

        networkmanager.networkAddress = menuJoin_IPServeur.text;
        networkmanager.StartClient();
    }

    /// <summary>
    /// Ferme le serveur ou quitte la connexion
    /// </summary>
    public void StopConnection()
    {
        if (NetworkServer.active)
            networkmanager.StopHost();
        else
            networkmanager.StopClient();
    }

    /// <summary>
    /// Quitter l'application
    /// </summary>
    public void Quit()
    {
        Application.Quit();
    }

    /// <summary>
    /// Cache tous les menus (pour ensuite n'afficher que celui qui nous intéresse).
    /// </summary>
    public void ClearMenu()
    {
        titre.SetActive(false);
        menuMain.SetActive(false);
        menuCreate.SetActive(false);
        menuJoin.SetActive(false);
        menuOptions.SetActive(false);
        HUD.SetActive(false);
        Score.SetActive(false);
    }

    /// <summary>
    /// Mise à jour des informations de la partie en cours lors de la création
    /// </summary>
    public void UpdateInfoGameCreate()
    {
        gamingManager.maps = menuCreate_Create_Maps.captionText.text;
        gamingManager.timeMatch = menuCreate_Create_TimeMatch.text;
        gamingManager.fragsMatch = menuCreate_Create_NumberFrags.text;
    }

    /// <summary>
    /// Lance la partie
    /// </summary>
    public void LaunchGame()
    {
        gamingManager.CmdInitGame();
        gamingManager.RpcStartGame();
    }

    /// <summary>
    /// Efface les champs pour le menu create join
    /// </summary>
    private void ClearMenuCreateJoin()
    {
        menuCreate_Players.text = "";
        menuCreate_Join_Maps.text = "";
        menuCreate_Join_TimeMatch.text = "";
        menuCreate_Join_NumberFrags.text = "";
    }

    /// <summary>
    /// Affiche l'IP publique du Serveur lors de la création
    /// </summary>
    private void ShowIPServer()
    {
        menuCreate_IPServeur.text = "Recherche en cours...";
        StartCoroutine(WaitShowIPServer());
    }

    /// <summary>
    /// Affiche l'IP du Serveur (en fin de téléchargement)
    /// </summary>
    /// <returns></returns>
    public IEnumerator WaitShowIPServer()
    {
        using (UnityWebRequest www = UnityWebRequest.Get("http://checkip.dyndns.org"))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                menuCreate_IPServeur.text = "???";
                yield break;
            }

            string myExtIP = www.downloadHandler.text;
            myExtIP = myExtIP.Substring(myExtIP.IndexOf(":") + 1);
            if (myExtIP.IndexOf("<") > 0)
                myExtIP = myExtIP.Substring(0, myExtIP.IndexOf("<"));
            else
                myExtIP = "???";

            menuCreate_IPServeur.text = myExtIP;
        }
    }
}
