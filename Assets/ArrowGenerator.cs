using UnityEngine;

public class ArrowGenerator : MonoBehaviour
{
    public GameObject arrowPrefab;      // ArrowPrefab 객체를 참조하는 변수
    float span = 1.0f;                  // 화살표 생성 간격(1초)
    float delta = 0;                    // 화살표 생성 후 지나온 시간 간격

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;   // 프레임마다 delta 추가
        if (this.delta > this.span)     // 1초가 지나면
        {
            this.delta = 0;
            GameObject go = Instantiate(arrowPrefab);   // 복사본 생성
            int px = Random.Range(-6, 7);               // -6 ~ 6 사이 임의의 수
            go.transform.position = new Vector3(px, 7, 0);
        }
    }
}
