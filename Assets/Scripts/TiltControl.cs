using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;


namespace TSTD
{
    [RequireComponent(typeof(Rigidbody))]
    public class TiltControl : MonoBehaviour
    {
        [SerializeField] private Vector3 acceleration = Vector3.zero;
        [SerializeField] private float moveSpeed;
        
        private Rigidbody _rigidbody;
        private Vector3 _startAcceleration;

        private void Start()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _startAcceleration = new Vector3(Input.acceleration.x, 0f, Input.acceleration.z);
        }

        private void Update()
        {
            acceleration.x = Input.acceleration.x;
            acceleration.z = Input.acceleration.y;
        }

        private void FixedUpdate()
        {
            if(Timer.startGameCountdown)
            {
                _rigidbody.AddForce(acceleration * moveSpeed);
            }
        }
    }
}