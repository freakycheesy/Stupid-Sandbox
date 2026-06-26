using Photon.Pun;
using UnityEngine;

public class Car : MonoBehaviourPunCallbacks, IPunObservable
{
    public Transform seat;
    public bool isSeated;
    public PhotonView view;
    //[SerializeField] private Transform carCameraPosition;
    public float horizontal, vertical;
    public GameObject[] enableGameObjectWhenSeated;

    // Car Physics
    public Rigidbody rb;

    public float forwardAccel = 8, reverseAccel = 4f, maxSpeed = 50f, turnStrength = 180, gravityForce = 10f, dragOnGround = 3f;

    private float speedInput, turnInput;

    private bool grounded = false;

    public LayerMask groundLayer;

    public float rayLength = 0.5f;

    public Transform rayPoint;

    public AudioSource engineSound;

    private void Start() {
        isSeated = false;
        engineSound.enabled = false;
        view = GetComponent<PhotonView>();
        rb = GetComponent<Rigidbody>();
        engineSound = GetComponent<AudioSource>();
        transform.rotation = Quaternion.Euler(0 , transform.rotation.eulerAngles.y, 0);
    }

    [PunRPC]
    public void ToggleSeat(int playerId = -1) {
        isSeated = !isSeated;
        playerId = -1;
    }

    public static NetworkPlayer FindNetworkPlayerById(int networkPlayerId)
    {
        NetworkPlayer networkPlayer = null;
        if (networkPlayerId < 0) return null;
        foreach(var v in FindObjectsOfType<NetworkPlayer>())
        {
            if(v.playerId == networkPlayerId)
            {
                networkPlayer = v;
            }
        }
        return networkPlayer;
    }

    private void Update()
    {
        speedInput = 0f;
        //ManagePassanger();
        foreach (GameObject gameObject in enableGameObjectWhenSeated)
        {
            gameObject.SetActive(isSeated);
        }
        if (!view.IsMine)
        {
            return;
        }
        else
        {
            if (isSeated)
            {

                if (vertical > 0)
                {
                    speedInput = vertical * forwardAccel * 1000f;
                }
                else if (vertical < 0)
                {
                    speedInput = vertical * reverseAccel * 1000f;
                }
                turnInput = horizontal;

                if (grounded)
                {
                    transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0f, turnInput * turnStrength * Time.deltaTime, 0f));
                }
            }
        }
        if (!isSeated)
        {
            engineSound.enabled = false;
            speedInput = 0f;
        }
    }

    private void FixedUpdate() {
        grounded = false;
        RaycastHit hit;
        if (Physics.Raycast(rayPoint.position, -transform.up, out hit, rayLength, groundLayer)) {
            grounded = true;

            // transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
        }

        if (grounded) {
            rb.drag = dragOnGround;
            if (Mathf.Abs(speedInput) > 0.25f) {
                rb.AddForce(transform.forward * speedInput);
                engineSound.pitch = 1.5f;
            }
            else {
                engineSound.pitch = 1;
            }
        }
        else {
            rb.drag = 0.25f;
            rb.AddForce(Vector3.up * -gravityForce * 75f);
        }
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(isSeated);
        }
        else
        {
            isSeated = (bool)stream.ReceiveNext();
        }
    }
}
