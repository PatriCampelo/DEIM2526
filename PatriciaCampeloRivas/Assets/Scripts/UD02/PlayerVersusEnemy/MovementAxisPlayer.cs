using UnityEngine;

public class MovementAxisPlayer : MonoBehaviour
{
    // Zona de variables globales.
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;

    private float _vertical;
    private float _horizontal;

    // Cogemos el Animator del Player para decidir cuando se ejecutan las animaciones
    private Animator _anim;

    private Ray _ray;
    private RaycastHit _hit;
    [SerializeField]
    private float _rayLength;
    [SerializeField]
    private LayerMask _layerMask;

    private Rigidbody _rb;
    [SerializeField]
    private float _forceJump;
    private bool _isGrounded;
    private bool _canJump;

    private void Awake()
    {

        // _anim apunta al componente Animator del 
        // Player (GameObject de este caso)
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        // Lo ponemos en el Update porque necesitamos poder usar las teclas
        // o botones constantemente
        InputPlayer();
        Move();
        Turn();
        Animating();

    }

    private void InputPlayer()
    {
        // Cogemos los ejes con GetAxis y entre () y con "" ponemos el nombre exacto
        // que tiene el eje en Project Settings

        // Metemos el eje horizontal en una variable de tipo float
        // Teclas A y D y las flechas > y <. Teclas ya mapeadas en Unity
        _horizontal = Input.GetAxis("Horizontal");
        // Metemos el eje vertical en una variable de tipo float
        // Teclas W y S y las flechas ^ y v. Teclas ya mapeadas en Unity
        _vertical = Input.GetAxis("Vertical");

       

    }

    // Podemos hacer todo en el metodo de arriba pero voy a separar cada uno
    private void Move()
    {

        //Aplicamos el valor del eje vertical al "translate"
        transform.Translate(Vector3.forward * _vertical * _speed * Time.deltaTime);

    }
    private void Turn()
    {
        //Aplicamos el valor del eje horizontal al "rotate"
        transform.Rotate(Vector3.up * _horizontal * _turnSpeed * Time.deltaTime);
    }

    private void Animating () 
    {

        if (_vertical != 0) // _vertical es distinto de 0.0f. EL Player se está moviendo
        {

            _anim.SetBool("IsMoving", true);

        }
        else // EL Player está quieto, _vertical es 0.0f
        {

            _anim.SetBool("IsMoving", false);

        }
    }
}
