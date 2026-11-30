using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Update()
{
    float horizontal = Input.GetAxisRaw("Horizontal");

    _rb.linearVelocity = new Vector2(horizontal * _speed, _rb.linearVelocity.y);

    if (horizontal < 0)
    {
        _facingLeft = true;
        _spriteRenderer.flipX = true;
    }
    else if (horizontal > 0)
    {
        _facingLeft = false;
        _spriteRenderer.flipX = false;
    }

    if (Input.GetKeyDown(KeyCode.W) && _isGrounded)
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jump);
        _isGrounded = false;
    }

    if (Input.GetKeyDown(KeyCode.Space))
    {
        Kick();
    }

    // Animation
    _animator.SetBool("walking", horizontal != 0);
    _animator.SetBool("jumping", !_isGrounded);
}
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("kick");
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
            _kickRight.SetActive(false);
        }
        else
        {
            _kickRight.SetActive(true);
            _kickLeft.SetActive(false);
        }

        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
