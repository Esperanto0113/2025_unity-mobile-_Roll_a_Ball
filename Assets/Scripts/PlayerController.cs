using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    Rigidbody rb;
    float MovementX, MovementY;
    int count;
    public TextMeshProUGUI countText;
    public GameObject WinTextObject, ReStartObject;
    public FixedJoystick Joystick;
    void Start()
    {
        count = 0;
        rb = GetComponent<Rigidbody>();
        SetCountText();
        WinTextObject.SetActive(false);
        ReStartObject.SetActive(false);
    }

    void FixedUpdate()
    {
        float moveHorixontal = Joystick.Horizontal;
        float moveVertical = Joystick.Vertical;
        Vector3 movement = new Vector3(moveHorixontal, 0.0f, moveVertical);
        rb.AddForce(movement * speed);
    }

    void OnMove(InputValue movevalue)
    {
        Vector2 moveVector = movevalue.Get<Vector2>();
        MovementX = moveVector.x;
        MovementY = moveVector.y;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            count += 1;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count" + count.ToString();
        if (count >= 12)
        {
            WinTextObject.SetActive(true);
            ReStartObject.SetActive(true);
        }
    }

    public void ReStartScence()
    {
        SceneManager.LoadScene("MiniGame");
    }
}