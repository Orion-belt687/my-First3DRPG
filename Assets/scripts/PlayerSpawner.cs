// PlayerSpawner.cs
using UnityEngine;
using Mirror;

public class PlayerSpawner : NetworkManager
{
    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        GameObject player = Instantiate(playerPrefab);
        // Ëæ»úÑÕÉ«
        player.GetComponent<Renderer>().material.color = Random.ColorHSV();
        NetworkServer.AddPlayerForConnection(conn, player);
    }
}
