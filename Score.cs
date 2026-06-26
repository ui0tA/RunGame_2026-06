using System;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    Text text;
    int score;

    Vector3 orgPos;
    float shake;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<Text>();
        orgPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //シェイク
        float y = MathF.Sin(Time.realtimeSinceStartup * 100.0f) * shake;
        transform.position = orgPos + new Vector3(0.0f,y,0.0f);

        shake -= Time.deltaTime * 15.0f;
        if(shake < 0.0f)
        {
            shake = 0.0f;
        }
    }

    public void AddScore(int value)
    {
        score += value;
        text.text = "Score : "+ String.Format("{0:D3}",score);

        shake = 5.0f;
    }
}
