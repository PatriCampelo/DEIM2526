using UnityEngine;

public class EggClone : MonoBehaviour
{
    // Zona de variables globales
    // "GameObject" porque el huevo es un objeto
    [SerializeField]
    private GameObject _egg;
    // Queremos coger la Posición y la Rotación del GameObject vacío que creamos
    // para que los huevos sigan al conejo. Ahí es donde vamos a instanciar el huevo
    [SerializeField]
    private Transform _posRotRabbit;
    // Serializamos las fuerzas para poder medir cuanta fuerza aplicamos
    [SerializeField]
    private float _forceY;
    [SerializeField]
    private float _forceZ;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        CreateEggs();

    }


    // Método para crear los huevos que llamamos desde el "Update"
    private void CreateEggs()
    {

        if (Input.GetMouseButtonDown(0))
        {
            
            // Instanciamos el huevo en la posición y rotación del conejo
            // Lo memorizamos para tener poder sobre él y poder ejercer una ffuerza
            GameObject cloneEgg = Instantiate(_egg, _posRotRabbit.position, _posRotRabbit.rotation);
            // Cogemos su componente RigidBody y lo memorizamos en una variable de tipo RigidBody
            // En este componente RigidBody es el de los clones del huevo. Y le aplicamos una fuerza
            // Hacemos el GetComponent aquí y no en el Awake porque no existe hasta que no instanciamos el huevo
            Rigidbody rbEgg = cloneEgg.GetComponent<Rigidbody>();
            // Aplico una fuerza hacia arriba en el espacio global de la escena
            rbEgg.AddForce(Vector3.up * _forceY);
            // Aplico una fuerza hacia delante en el eje Z local, del propio conejo
            rbEgg.AddForce(transform.forward * _forceZ);

        }
        // Podríamos hacer que los huevos desaparezcan pero como es un conejo que "Reparte" 
        //supongo que se los quedará alguien
    }
}
