using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

        public float speed = 5f;

    // Update is called once per frame
    void Update()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        transform.Translate(new Vector3( Horizontal * Time.deltaTime, 0, 0));
    }
}
