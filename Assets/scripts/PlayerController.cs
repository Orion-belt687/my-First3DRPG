// PlayerController.cs
using UnityEngine;
using Mirror;

public class PlayerController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    private Vector3 targetPosition;

    void Update()
    {
        if (isLocalPlayer)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    targetPosition = hit.point;
                    CmdMoveTo(targetPosition);
                }
            }
        }
        // Æ½»¬ÒÆ¶¯
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
    }

    [Command]
    void CmdMoveTo(Vector3 pos)
    {
        targetPosition = pos;
        RpcMoveTo(pos);
    }

    [ClientRpc]
    void RpcMoveTo(Vector3 pos)
    {
        targetPosition = pos;
    }
}
