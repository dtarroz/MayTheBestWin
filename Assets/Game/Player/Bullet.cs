using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed = 300;
    public Vector3? target;
    public Vector3? direction;

    /// <summary>
    /// Vitesse progressive car le début et toujours non visible avec 'Vector3.MoveTowards' et le Trail Renderer ???!
    /// </summary>
    private float progressiveSpeed = 1;

    // Update is called once per frame
    void Update()
    {
        if (target != Vector3.zero)
            transform.position = Vector3.MoveTowards(transform.position, target.Value, progressiveSpeed * Time.deltaTime);
        else
            transform.position = transform.position + direction.Value * progressiveSpeed * Time.deltaTime;

        progressiveSpeed = speed;
    }
}
