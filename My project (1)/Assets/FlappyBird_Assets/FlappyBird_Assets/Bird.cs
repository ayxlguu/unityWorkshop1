using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class Bird : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] Vector2 flapForce = new Vector2(0, 1);

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        if(Input.GetKeyDown(KeyCode.Space)) {
            rb.linearVelocity = flapForce;
        } 
    }

    private void OnCollisionEnter2D(Collision2D other) {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
