using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Vector3 offset = new Vector3(0.0f, 0.0f, -10.0f);
    GameObject player;

    float shake;
    float shakeVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
       Vector3 newPosition  = new Vector3(player.transform.position.x,
                                player.transform.position.y, 0.0f) + offset;


        //üŒ`•âŠ®BO‚Â–Ú‚Ì”š‚Å‡¬

        float x = Mathf.Sin(Time.realtimeSinceStartup * 50.0f) * shake * 0.3f;
        float y = Mathf.Sin(Time.realtimeSinceStartup * 100.0f) * shake * 0.7f;

        transform.position = Vector3.Lerp(transform.position, newPosition, 0.1f) + new Vector3(x, y, 0.0f);

        shake = Mathf.SmoothDamp(shake, 0.0f, ref shakeVelocity, 0.1f);

        if (shake < 0.0f)
        {
            shake = 0.0f;
        }
    }

    public void Shake()
    {
        shake = 0.5f;
        shakeVelocity = 0.0f;
    }
}

