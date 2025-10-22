using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutInLoop : MonoBehaviour
{
    public RectTransform[] CutIn;
    public RectTransform steal;
    public float BackGroundSpeed;
    public float _moveSpeed;
    public float stopTime;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CutIn[0].Translate(Vector3.right * BackGroundSpeed * Time.deltaTime);
        if (CutIn[0].localPosition.x >= 1080)
        {
            CutIn[0].localPosition = new Vector3(-1080, 0, 0);
        }
        CutIn[1].Translate(Vector3.right * BackGroundSpeed * Time.deltaTime);
        if (CutIn[1].localPosition.x >= 1080)
        {
            CutIn[1].localPosition = new Vector3(-1080, 0, 0);
        }

        if (steal.localPosition.x >= 0 && steal.localPosition.x <= 1 && stopTime > 0)
        {
            stopTime -= Time.deltaTime;
        }
        else if (stopTime <= 0)
        {
            steal.Translate(Vector3.right * _moveSpeed * Time.deltaTime);
        }
    }
}
