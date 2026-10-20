using UnityEngine;

public class kapsula : MonoBehaviour
{
    public Vector3 startPos;
    public Vector3 endPos;
    public float duration = 3;
    private float time = 0;
    void start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        float t = Mathf.PingPong(time/duration, 1);
        transform.position=Vector3.Lerp(startPos, endPos, t);

    }
}