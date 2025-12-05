using NUnit.Framework;
using System.Text;
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    
    //Zona de variables globales

    // Cogemos el Animator del Player para decidir cuando se ejecutan las animaciones
    private Animator _anim;
    [SerializeField]
    private Collider _colliderAttack;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        InputAttack();
        EnableColliderAttack();
        DisableColliderAttack();
    }

    private void InputAttack()
    {

        if ( Input.GetMouseButtonDown(0)) 
        {

            Attack();

        }

    }

    private void Attack()
    {

        _anim.SetTrigger("Attack");

    }

    private void EnableColliderAttack()
    {

        // Habilito el componente para el collider de la espada
        _colliderAttack.enabled = true; 

    }

    private void DisableColliderAttack()
    {

        // Deshabilito el componente para el collider de la espada
        _colliderAttack.enabled = false;

    }

}
