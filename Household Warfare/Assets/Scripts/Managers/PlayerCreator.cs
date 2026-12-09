using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCreator : MonoBehaviour
{
    [SerializeField] PlayerInputManager inputManager;
    [SerializeField] GameObject playerPrefab;

    public void Start()
    {
        inputManager.playerPrefab = playerPrefab;
        inputManager.JoinPlayer();
    }
}
