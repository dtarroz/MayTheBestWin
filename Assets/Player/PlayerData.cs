using UnityEngine.Networking;

public struct PlayerData
{
    /// <summary>
    /// GUI unique sur le joueur
    /// </summary>
    public string ID;

    /// <summary>
    /// Le nom du joueur
    /// </summary>
    public string Name;

    /// <summary>
    /// Indicateur si c'est l'hote de la partie ou non
    /// </summary>
    public bool IsHost;

    /// <summary>
    /// Son rang par rapport à tous les joueurs
    /// </summary>
    public int Ranking;

    /// <summary>
    /// Son positionnement d'affichage
    /// </summary>
    public int Position;

    /// <summary>
    /// Le nombre de frags (joueur mort)
    /// </summary>
    public int NbFrags;
    
    /// <summary>
    /// Le nombre de mort du joueur
    /// </summary>
    public int NbDeaths;
}

public class PlayerDataList : SyncListStruct<PlayerData>
{ }