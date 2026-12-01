using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovements : MonoBehaviour
{
    private float _horizontalMovement = 0;
    private float _speed = 5f;
    private Rigidbody2D _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = new Vector2(_horizontalMovement * _speed, _rb.linearVelocityY);

    }
    
    public void Move(InputAction.CallbackContext context) {
        _horizontalMovement = context.ReadValue<Vector2>().x;
    }
    
    
}
