using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;


public class PlayerController : MonoBehaviour
{

    private GameControls controls;

    private bool isAirborneUncontrolled = false;

    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _moveSpeed = 10f;


    private Vector3 clickPos;
    private Vector3 birakilanPos;
    private Vector2 _direction;




    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (isAirborneUncontrolled && collision.gameObject.CompareTag("Ground"))
        {

            isAirborneUncontrolled = false;
        }
    }
    private void Awake()
    {
        //Time.timeScale = 2;
        controls = new GameControls();


        controls.Player.ClickAndDrag.performed += context => OnClickStart();


        controls.Player.ClickAndDrag.canceled += context => OnClickRelease();


        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        controls.Player.Disable();
    }


    private void OnClickStart()
    {
        if (clickPos.y > birakilanPos.y)
        {
            Vector3 mousePos = Pointer.current.position.ReadValue();


            mousePos.z = 10f;
            clickPos = Camera.main.ScreenToWorldPoint(mousePos);
            clickPos.z = 0f;
        }
    }


    private void OnClickRelease()
    {
        if (!isAirborneUncontrolled)
        {
            if (clickPos.y < birakilanPos.y)
                return;
            
            Vector3 mousePos = Pointer.current.position.ReadValue();

            mousePos.z = 10f;
            mousePos.z = 10f;
            birakilanPos = Camera.main.ScreenToWorldPoint(mousePos);
            birakilanPos.z = 0f;



            _direction = birakilanPos - clickPos;

            float distance = _direction.magnitude;

            float clampedDistance = Mathf.Min(distance, 3f);

            _direction = clampedDistance * 2 * _direction.normalized;

            _rb.AddForce(_moveSpeed * -1 * _direction, ForceMode2D.Impulse);

            isAirborneUncontrolled = true;
        }



    }
}
