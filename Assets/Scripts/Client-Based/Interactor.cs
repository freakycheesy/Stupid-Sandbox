using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviourPunCallbacks
{
    [SerializeField]
    InputActionProperty specialInput;
    [SerializeField] 
    InputActionProperty interactInput;
    [SerializeField] 
    Transform target;
    [SerializeField]
    GameObject interactionUI;
    public bool isSeated;
    PhotonView view;
    PlayerMovement playerMovement;
    NetworkPlayer networkPlayer;
    Car car;

    private void Start() {
        isSeated = false;
        view = GetComponent<PhotonView>();
        playerMovement = GetComponent<PlayerMovement>();
        networkPlayer = GetComponent<NetworkPlayer>();
        interactionUI = GameObject.FindGameObjectWithTag("interactionUI");
    }

    private void Update() {
        if (!view.IsMine) return;
        BasicInteractor();
        CarInteractor();
        InteractionUI();
    }

    void BasicInteractor() {
        if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f)) {
            PhotonView interactableView = hit.transform.gameObject.GetComponent<PhotonView>();
            Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
            if (interactable != null) {
                if (interactInput.action.WasPressedThisFrame()) {
                    Debug.Log("WasPressedThisFrame");
                    interactableView.RequestOwnership();
                    interactableView.RPC("Pressed", RpcTarget.AllBuffered);
                }
                if (interactInput.action.WasPerformedThisFrame()) {
                    Debug.Log("WasPerformedThisFrame");
                    interactableView.RequestOwnership();
                    interactableView.RPC("Performed", RpcTarget.AllBuffered);
                }
                if (interactInput.action.WasReleasedThisFrame()) {
                    Debug.Log("WasReleasedThisFrame");
                    interactableView.RequestOwnership();
                    interactableView.RPC("Released", RpcTarget.AllBuffered);
                }
            }
        }
    }

    void CarInteractor() {     
        if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f) && interactInput.action.WasPerformedThisFrame()) {
            PhotonView interactableView = hit.transform.gameObject.GetComponent<PhotonView>();
            car = hit.transform.gameObject.GetComponent<Car>();
            if (car != null) {
                view.RPC(nameof(Car.ToggleSeat), RpcTarget.AllBuffered);
                Debug.Log("WasPerformedThisFrame");
                interactableView.RequestOwnership();
                interactableView.RPC("ToggleSeat", RpcTarget.AllBuffered, !car.isSeated ? networkPlayer.playerId : -1);
                isSeated = car.isSeated;
            }
        }
    }

    void InteractionUI() {
        if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f)) {
            PhotonView interactableView = hit.transform.gameObject.GetComponent<PhotonView>();
            Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
            Car carInteractable = hit.transform.gameObject.GetComponent<Car>();
            if (interactableView != null && (interactable != null || carInteractable != null)) {
                interactionUI.SetActive(true);
            }
            else {
                interactionUI.SetActive(false);
            }
        }
        else {
            interactionUI.SetActive(false);
        }
    }

    private void LateUpdate() {
        if(car != null) car.engineSound.enabled = isSeated;
        if (isSeated && car.view.IsMine && !GetComponent<WeaponTarget>().isDead) {
            if(transform.parent != car.transform.parent)
                transform.parent = car.transform.parent;

            playerMovement.view.RPC(nameof(PlayerMovement.StartCrouch), RpcTarget.All);
            transform.position = car.seat.position;
            GetComponent<Rigidbody>().position = car.seat.position;
            GetComponent<Rigidbody>().rotation = car.seat.rotation;
            playerMovement.x = 0;
            playerMovement.y = 0;
            car.horizontal = playerMovement.moveInput.action.ReadValue<Vector2>().x;
            car.vertical = playerMovement.moveInput.action.ReadValue<Vector2>().y;        
            if (playerMovement.crouching || playerMovement.jumping || GetComponent<WeaponTarget>().isDead) {
                car.GetComponent<PhotonView>().RPC(nameof(Car.ToggleSeat), RpcTarget.AllBuffered, -1);
                playerMovement.view.RPC(nameof(PlayerMovement.StopCrouch), RpcTarget.All);
                isSeated = false;
            }
        }
        else if(!isSeated || car.view.IsMine || GetComponent<WeaponTarget>().isDead) {
            GetComponent<Rigidbody>().rotation = Quaternion.identity;
            car = null;
        }
    }

}
