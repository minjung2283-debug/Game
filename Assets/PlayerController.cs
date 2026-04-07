using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    
    public void LButtonDown()
    {
        transform.Translate(-3, 0, 0);
        // GetComponent<Rigidbody2D>().AddForce(Vector2.left * 2, ForceMode2D.Force);
    }

    public void RButtonDown()
    {
        transform.Translate(3, 0, 0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow)) LButtonDown();
        if (Input.GetKeyDown(KeyCode.RightArrow)) RButtonDown();
    }
}
