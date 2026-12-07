using UnityEngine;

public class secondfaze : MonoBehaviour
{
    private float speed = 5f;
    private int distance;

    public UnityEngine.UI.Text scoreText;
    public Camera camera1;

    void Start()
    {
        if (camera1 != null)
        {
            camera1.backgroundColor = new Color32(0x27, 0x78, 0x3A, 0xFF);
        }
    }

    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime * speed);

        distance = Mathf.Max(0, Mathf.FloorToInt(-transform.position.x));

        if (scoreText != null)
        {
            scoreText.text = distance.ToString();
        }
    }
}
