using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public float speed = 0.1f;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * 20);
    }
}
