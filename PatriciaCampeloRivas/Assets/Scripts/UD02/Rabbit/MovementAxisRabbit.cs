using UnityEngine;

public class MovementAxisRabbit : MonoBehaviour
{

    // Zona de variables globales. Las hacemos globales para poder controlar la velocidad
    // de rotación y de movimiento
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;
    private float _vertical;
    private float _horizontal;


    // Update is called once per frame
    void Update()
    {
        // Lo ponemos en el Update porque necesitamos poder usar las teclas
        // o botones constantemente
        InputRabbit();
        Move();
        Turn();
    }

    private void InputRabbit()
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

}
