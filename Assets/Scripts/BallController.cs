using System;
using RDG;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    
    public Vector3 gravityVector;
    
    public float speed = 100f;
    
    private Rigidbody _rb;
    private AudioSource _impactSound;
    private AudioSource _rollLoop;

    private float _lastFrameSpeed;
    private bool _canVibrate = false;
    
    // Start is called before the first frame update
    void Start()
    {
        _impactSound = GetComponents<AudioSource>()[0];
        _rollLoop = GetComponents<AudioSource>()[1];
        
        _rb = GetComponent<Rigidbody>();
        
        Input.gyro.enabled = true;

        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        
        Invoke(nameof(ActivateVibration), 1);
    }

    // Update is called once per frame
    void Update()
    {
        // Keyboard input
        if (Input.GetKey(KeyCode.UpArrow))
        {
            _rb.AddForce(speed * Time.deltaTime * new Vector3(0, 0, 1));
        }
        
        if (Input.GetKey(KeyCode.DownArrow))
        {
            _rb.AddForce(speed * Time.deltaTime * new Vector3(0, 0, -1));
        }
        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            _rb.AddForce(speed * Time.deltaTime * new Vector3(-1, 0, 0));
        }
        
        if (Input.GetKey(KeyCode.RightArrow))
        {
            _rb.AddForce(speed * Time.deltaTime * new Vector3(1, 0, 0));
        }
        
        // Gyro input
        gravityVector = Input.gyro.gravity;
        
        var movement = new Vector3(Math.Abs(gravityVector.x) > 0.05f ? gravityVector.x : 0,
            0,
            Math.Abs(gravityVector.y) > 0.05f ? gravityVector.y : 0);

        // Recognize collision
        var newFrameSpeed = _rb.linearVelocity.magnitude;

        if (_lastFrameSpeed - newFrameSpeed > 1)
        {
            _impactSound.pitch = Random.Range(0.85f, 1.15f);
            _impactSound.volume = (_lastFrameSpeed - newFrameSpeed) / 10;
            _impactSound.Play();

            if (gameManager.shouldVibrate && _canVibrate)
            {
                Vibration.Vibrate(100, (int) Math.Clamp((_lastFrameSpeed - newFrameSpeed) * 10, 1, 255));
            }
        }
        
        _rb.AddForce(speed * Time.deltaTime * movement);
        _rollLoop.volume = newFrameSpeed / 10; // At speed of 10 volume will max out at 1
        
        _lastFrameSpeed = newFrameSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            if (gameManager.shouldVibrate)
            {
                Vibration.Vibrate(500);
            }
            
            GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>().WinRound();
        }
    }

    private void ActivateVibration()
    {
        _canVibrate = true;
    }
}
