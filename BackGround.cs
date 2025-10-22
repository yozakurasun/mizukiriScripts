using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGround : MonoBehaviour
{
    public float BackGroundSpeed;
    public RectTransform[] Clowd;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Clowd[0].Translate(Vector3.right * BackGroundSpeed * 0.7f * Time.deltaTime);
        if (Clowd[0].localPosition.x >= 2000)
        {
            Clowd[0].localPosition = new Vector3(-2000, 500, 0);
        }
        Clowd[1].Translate(Vector3.right * BackGroundSpeed * 0.7f * Time.deltaTime);
        if (Clowd[1].localPosition.x >= 2000)
        {
            Clowd[1].localPosition = new Vector3(-2000, 500, 0);
        }
    }
}
