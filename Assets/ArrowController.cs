using UnityEngine;

public class ArrowController : MonoBehaviour
{
    GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("player_0");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, -0.1f, 0);       // 낙하
        if (transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }

        // // 검양이랑 충돌 처리
        // Vector2 arrow = transform.position;
        // Vector2 cat = player.transform.position;
        // Vector2 direction = arrow - cat;        // 방향과 거리를 가지는 벡터
        // float distance = direction.magnitude;   // 거리
        // float r1 = 0.5f;                        // 화살표의 반지름(충돌체의 크기)
        // float r2 = 1.0f;                        // 고양이의 반지름
        
        // if (distance < r1 + r1)
        // {
        //     Debug.Log("Arrow hit!!");
        //     Destroy(gameObject);
        // }
    }

    // // 충돌 처리(물리적 법칙 적용)
    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if (collision.gameObject.CompareTag("Player"))
    //     {
    //         Debug.Log("Arrow hit!!");
    //         Destroy(gameObject);
    //     }
    // }

    // 충돌 탐지만(물리법칙 적용 x)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Arrow hit!! -- OnTrigger");
            Destroy(gameObject);
        }
    }
}
