using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    float start_pos;
    float background_length;
    public GameObject cam;
    public float relative_movemenst_speed;

    private void Start()
    {
        start_pos = transform.position.x;
        background_length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        float distance = cam.transform.position.x * relative_movemenst_speed;
        float movement = cam.transform.position.x * (1 - relative_movemenst_speed);
        transform.position = new Vector3(start_pos + distance, transform.position.y, transform.position.z);


        if (movement > start_pos + background_length)
        {
            Debug.Log("Movement:");
            start_pos += background_length;
        }
        else if(movement <start_pos - background_length)
        {
            start_pos -= background_length;
        }
        
    }
}
