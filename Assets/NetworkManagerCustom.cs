using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkManagerCustom : NetworkManager {

    public GamingManager gamingManager;
    public MenuManager menuManager;

    /// <summary>
    /// Sur le Serveur - Connexion d'un client
    /// </summary>
    /// <param name="conn"></param>
    public override void OnServerConnect(NetworkConnection conn)
    {
        base.OnServerConnect(conn);

        // Si la partie est déjà en jeu, on refuse la connexion du client
        if (gamingManager.inGame)
            conn.Disconnect();
    }

    /// <summary>
    /// Sur le Serveur - Le client s'est déconnecté
    /// </summary>
    /// <param name="conn"></param>
    public override void OnServerDisconnect(NetworkConnection conn)
    {
        if (conn.playerControllers.Count > 0)
        {
            PlayerController player = conn.playerControllers[0].gameObject.GetComponent<PlayerController>();
            gamingManager.RemovePlayer(player.ID);
        }

        base.OnServerDisconnect(conn);
    }
    
    /// <summary>
    /// Sur le Client - A la déconnecté mais je n'ai pu le faire fonctionner que lorsque le Serveur est coupé
    /// </summary>
    /// <param name="conn"></param>
    public override void OnClientDisconnect(NetworkConnection conn)
    {
        base.OnClientDisconnect(conn);

        // Affiche le menu général si le serveur est coupé
        menuManager.EnabledMainCamera(true);
        menuManager.ShowMenuMain();
    }
}
