using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mirror;

public class NetworkManagerCustom : NetworkManager {

    public GamingManager gamingManager;
    public MenuManager menuManager;

    /// <summary>
    /// Sur le Serveur - Connexion d'un client
    /// </summary>
    /// <param name="conn"></param>
    public override void OnServerConnect(NetworkConnectionToClient conn)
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
    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        // Mirror a supprimé NetworkConnection.playerControllers : on retrouve le joueur
        // associé à cette connexion via NetworkIdentity.connectionToClient
        PlayerController player = NetworkServer.spawned.Values
            .Where(identity => identity.connectionToClient == conn)
            .Select(identity => identity.GetComponent<PlayerController>())
            .FirstOrDefault();

        if (player != null)
            gamingManager.RemovePlayer(player.ID);

        base.OnServerDisconnect(conn);
    }
    
    /// <summary>
    /// Sur le Client - A la déconnecté mais je n'ai pu le faire fonctionner que lorsque le Serveur est coupé
    /// </summary>
    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();

        // Affiche le menu général si le serveur est coupé
        menuManager.EnabledMainCamera(true);
        menuManager.ShowMenuMain();
    }
}
