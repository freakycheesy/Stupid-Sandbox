using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public NetPlayer MyNetPlayer { get; set; }
    public Pause MyPause { get; set; }
    public SpawnMenu MySpawnMenu { get; set; }
    public PlayerUI MyUI { get; set; }

    public PlayerMovement movement;
    public CameraControls camera;
    public PlayerInput input;
}
