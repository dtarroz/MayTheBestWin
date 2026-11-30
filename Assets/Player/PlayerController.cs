using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityStandardAssets.Characters.FirstPerson;

public class PlayerController : NetworkBehaviour
{
    public GameObject eyes;
    public GameObject bulletSpawn;
    public GameObject bullet;
    public GameObject body;
    public GameObject firstPersonCharacter;
    public Material[] materialColors;
    public AudioClip soundFire;
    public AudioClip soundHurt;
    public AudioClip soundShootOK;
    public AudioClip soundImpact;

    /// <summary>
    /// Identifiant unique du joueur
    /// </summary>
    public string ID;

    /// <summary>
    /// Le nom du Joueur
    /// </summary>
    [SyncVar]
    public string Name;

    /// <summary>
    /// La vie du joueur
    /// </summary>
    [SyncVar]
    public int health;

    private static GamingManager gamingManager;
    private FirstPersonController fpcLocal;
    private Renderer bodyRenderer;
    private AudioSource[] audioSource; // O Tire, 1 Blessé, 2 Impact, 3 Tir Valide
    private float shootDelay;
    private float shootTimer;

    /// <summary>
    /// Initialisation
    /// </summary>
    void Start()
    {
        // Récupération du GamingManager
        if (gamingManager == null)
            gamingManager = GameObject.FindGameObjectsWithTag("GamingManager")[0].GetComponent<GamingManager>();

        // Joueur Local
        if (isLocalPlayer)
        {
            fpcLocal = GetComponent<FirstPersonController>();
            audioSource = firstPersonCharacter.GetComponents<AudioSource>();

            ID = Guid.NewGuid().ToString();
            CmdSetID(ID);

            CmdSetName(gamingManager.menuManager.Option_PlayerName);

            gamingManager.SetPlayerLocal(this.gameObject);
            CmdAddPlayer(NetworkServer.active);

            eyes.SetActive(false);

            shootTimer = Time.time;
        }

        bodyRenderer = body.GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isLocalPlayer || !fpcLocal.movementEnabled)
            return;

        // Affiche le joueur ciblé
        RaycastHit hit;
        string nameTarget = "";
        Ray rayCameraCible = new Ray(fpcLocal.playerMainCamera.transform.position, fpcLocal.playerMainCamera.transform.forward);
        bool hitOK = Physics.Raycast(rayCameraCible, out hit, gamingManager.distanceRayCastMax);
        if (hitOK)
        {
            PlayerController plc = hit.collider.GetComponentInParent<PlayerController>();
            if (plc != null)
                nameTarget = plc.Name;
        }
        gamingManager.menuManager.hudTarget.text = nameTarget;

        // Le joueur tire
        if (Input.GetButtonDown("Fire"))
        {
            if (Time.time > shootTimer)
            {
                // Envoie le tir au serveur
                CmdPlayerShoot(fpcLocal.playerMainCamera.transform.position, fpcLocal.playerMainCamera.transform.forward, bulletSpawn.transform.position);

                // Animation du tir en local
                AnimationBullet(bulletSpawn.transform.position, (hitOK ? hit.point : Vector3.zero), fpcLocal.playerMainCamera.transform.forward, false, hitOK);

                shootTimer = Time.time + shootDelay;
            }
        }

        // Les scores
        if (Input.GetButtonDown("Score"))
            gamingManager.menuManager.ShowScore();
        if (Input.GetButtonUp("Score"))
            gamingManager.menuManager.ShowHUD();
    }

    /// <summary>
    /// Active ou désactive les cameras du joueur
    /// </summary>
    /// <param name="enabled">true pour activer, sinon false</param>
    public void EnabledCamera(bool enabled)
    {
        firstPersonCharacter.GetComponent<Camera>().enabled = enabled;
        firstPersonCharacter.GetComponentsInChildren<Camera>(true).Where(c => c.name == "CameraAlways").First().enabled = enabled;

        // Audio Listener
        firstPersonCharacter.GetComponent<AudioListener>().enabled = true;
    }

    /// <summary>
    /// Active ou désactive les movements du joueur
    /// </summary>
    /// <param name="enabled">true pour activer, sinon false</param>
    public void EnabledMovement(bool enabled)
    {
        fpcLocal.movementEnabled = enabled;
    }

    /// <summary>
    /// Récupére le Material courant du joueur
    /// </summary>
    /// <returns></returns>
    public Material GetCurrentMaterial()
    {
        return bodyRenderer.sharedMaterial;
    }

    /// <summary>
    /// Mise à jour des Options
    /// </summary>
    public void UpdateOptions()
    {
        this.fpcLocal.UpdateOptions(gamingManager.menuManager.Option_Volume);

        audioSource[0].volume = gamingManager.menuManager.Option_Volume * 0.3f; // Tire
        audioSource[1].volume = gamingManager.menuManager.Option_Volume;        // Blessé
        audioSource[2].volume = gamingManager.menuManager.Option_Volume * 0.3f; // Impact
        audioSource[3].volume = gamingManager.menuManager.Option_Volume;        // Tir Valide
    }

    /// <summary>
    /// Positionnement du joueur local
    /// </summary>
    /// <param name="position">La nouvelle position</param>
    /// <param name="rotation">La nouvelle rotation</param>
    [ClientRpc]
    public void RpcRespawn(Vector3 position, Quaternion rotation)
    {
        if (isLocalPlayer)
        {
            position.y += 2;
            transform.position = position;
            transform.rotation = rotation;

            // Remet la camera à la position de départ (viseur à 0)
            fpcLocal.playerMainCamera.transform.localRotation = Quaternion.Euler(0, 0, 0);

            fpcLocal.UpdateRotation();
        }
    }

    /// <summary>
    /// Changement le rang du joueur pour la modification de sa couleur ou de son timer de tir
    /// </summary>
    /// <param name="ranking">le rang</param>
    [ClientRpc]
    public void RpcSetRanking(int ranking)
    {
        bodyRenderer.sharedMaterial = materialColors[ranking - 1];
        shootDelay = 1f / ranking;
    }

    /// <summary>
    /// Sound quand le joueur se fait toucher
    /// </summary>
    [ClientRpc]
    public void RpcSoundHurt()
    {
        if(isLocalPlayer)
            audioSource[1].PlayOneShot(soundHurt);
    }

    /// <summary>
    /// Sound quand le joueur a tiré sur un joueur
    /// </summary>
    [ClientRpc]
    public void RpcSoundShootOK()
    {
        if (isLocalPlayer)
            audioSource[3].PlayOneShot(soundShootOK);
    }

    /// <summary>
    /// Tire une balle visuel (vers un point ou une direction)
    /// </summary>
    /// <param name="origin">point d'origine du tir</param>
    /// <param name="target">point de la cible</param>
    /// <param name="direction">direction</param>
    /// <param name="soundAtOrigin">true pour un son à l'emplacement d'origine</param>
    /// <param name="soundAtImpact">true pour un son d'impact sur le target</param>
    public void AnimationBullet(Vector3 origin, Vector3 target, Vector3 direction, bool soundAtOrigin, bool soundAtImpact)
    {
        GameObject b = GameObject.Instantiate<GameObject>(bullet, origin, Quaternion.identity);
        Bullet bul = b.GetComponent<Bullet>();
        bul.target = target;
        bul.direction = direction;

        // Son du Shoot
        if (soundAtOrigin)
            AudioSource.PlayClipAtPoint(soundFire, origin, audioSource[0].volume * 2f);
        else
            audioSource[0].PlayOneShot(soundFire);

        if(soundImpact)
            AudioSource.PlayClipAtPoint(soundImpact, target, audioSource[2].volume);

        Destroy(b, 2);
    }

    /// <summary>
    /// Mise à jour du Nom du Joueur sur tous les clients
    /// </summary>
    /// <param name="name">Le nom du joueur</param>
    [Command]
    private void CmdSetName(String name)
    {
        Name = name;
    }

    /// <summary>
    /// Mise à jour de l'identifiant unique du joueur sur le Serveur
    /// </summary>
    /// <param name="id">L'identifiant unique</param>
    [Command]
    private void CmdSetID(String id)
    {
        ID = id;
    }

    /// <summary>
    /// Ajoute le joueur dans la liste des joueurs sur le Serveur
    /// </summary>
    /// <param name="isHost">true si c'est l'hote</param>
    [Command]
    private void CmdAddPlayer(bool isHost)
    {
        gamingManager.AddPlayer(ID, Name, isHost);
    }

    /// <summary>
    /// Le joueur tire
    /// </summary>
    /// <param name="origin">l'origine du tir</param>
    /// <param name="direction">la direction du tir</param>
    [Command]
    private void CmdPlayerShoot(Vector3 originCamera, Vector3 direction, Vector3 originGun)
    {
        gamingManager.PlayerShoot(ID, originCamera, direction, originGun);
    }
}
