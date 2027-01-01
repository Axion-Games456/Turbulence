using UnityEngine;

public class RockMove : MonoBehaviour
{
    [SerializeField] private float rockSpeed;
    [SerializeField] private float deadZone;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * rockSpeed * Time.deltaTime);

        // destroy the rocks if they go past the dead zone
        if (transform.position.x <= deadZone)
        {
            Destroy(gameObject);
        }
    }
}
