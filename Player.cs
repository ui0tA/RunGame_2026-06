using UnityEditor.Animations;
using UnityEditor.Rendering;
using UnityEngine.UI;
using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    [SerializeField] float jumpPower = 10.0f;
    [SerializeField] float movePower = 10.0f;
    [SerializeField] GameObject explosion;
    [SerializeField] AudioClip jumpAudio;
    [SerializeField] Score score;


    [SerializeField] int  hp = 3;
    [SerializeField] GameObject life;
    [SerializeField] Transform lifeParent;

    [SerializeField] float energy = 100.0f;
    [SerializeField] float moveCost = 0.5f;
    [SerializeField] float jumpCost = 5.0f;

    [SerializeField] private Slider energySlider;
    [SerializeField] private float maxEnergy = 100;

    [SerializeField] CameraController cameraController;

    new Rigidbody2D rigidbody2D;
    private GameObject[] lifes;
    AudioSource audioSource;


    Vector3 orgPos;
    float shake;


    Animator animator;

    bool isGround = false;
    private float previousX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        energy = maxEnergy;

        lifes = new GameObject[hp];

        for (int i = 0;i < hp; i++)
        {
            GameObject heart = Instantiate(life, lifeParent);

            RectTransform rect = heart.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(i * 50, 0);

            lifes[i] = heart;
        }

        energySlider.maxValue = maxEnergy;
        energySlider.value = energy;

        previousX = transform.position.x;
        orgPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        bool touch = false;

        //画面タッチ
        if (Input.touchCount > 0)
        {
            if (Input.GetTouch(0).phase == TouchPhase.Began)
            {
                touch = true;
            }
        }
        //マウス入力
        if (Input.GetMouseButtonDown(0))
        {
            touch = true;
        }

        //タッチorマウスがあった場合ジャンプ
        if (touch && isGround) 
        {
            rigidbody2D.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            //ジャンプ効果音
            audioSource.PlayOneShot(jumpAudio);
            energy -= jumpCost;
        }
        //無条件に右に動かす
        rigidbody2D.AddForce(Vector2.right * movePower, ForceMode2D.Force);
        //impurseは一発の力、forceは継続

        //アニメーション切り替え
        if (!isGround && rigidbody2D.linearVelocity.y < 0.0f)
        {
            animator.SetBool("Fall",true);
        }
        else
        {
            animator.SetBool("Fall", false);
        }

        //距離を図る
        float moveDistance = transform.position.x - previousX;
        if (moveDistance > 0.0f) 
        {
            energy -= moveDistance * moveCost;
        }

        previousX = transform.position.x;

        if (energy <= 0)
        {
            energy = 0;
            //リザルトにいく
        }

        //メーター表示切替
        energy = Mathf.Clamp(energy,0,maxEnergy);

        energySlider.value = energy;

        //シェイク

    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Field")
            isGround = true;

        if (col.gameObject.tag == "Block")
        {
            Damage(1);
        }

    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.tag == "Field")
            isGround = false;
            
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag == "Item")
        {
            GameObject.Destroy(col.gameObject);
                                                                //エフェクトの位置と回転(identity=回らない)
            GameObject newExplosion = Instantiate(explosion, col.transform.position, Quaternion.identity);
        
            GameObject.Destroy(newExplosion,0.25f);
            score.AddScore(1);
        }
    }

    //ブロックに当たったらスタミナ１減る
    public void Damage(int damage)
    {
        hp -= damage;
        cameraController.Shake();
        if (hp < 0)
        {
            hp = 0;
        }

        for (int i = 0; i < lifes.Length; i++)
        {
            lifes[i].SetActive(i < hp);
        }

        if (hp == 0)
        {
            //リザルトシーンに跳ぶ
        }
    }

}
