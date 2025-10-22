using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public float BackGroundSpeed;
    public RectTransform[] BackGround;
    public RectTransform[] Clowd;
    public Animator TitlePlayer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BackGround[0].Translate(Vector3.right * -BackGroundSpeed * Time.deltaTime);
        if (BackGround[0].localPosition.x <= -2000)
        {
            BackGround[0].localPosition = new Vector3(2000, -60, 0);
        }
        BackGround[1].Translate(Vector3.right * -BackGroundSpeed * Time.deltaTime);
        if (BackGround[1].localPosition.x <= -2000)
        {
            BackGround[1].localPosition = new Vector3(2000, -60, 0);
        }

        Clowd[0].Translate(Vector3.right * -BackGroundSpeed * 0.2f * Time.deltaTime);
        if (Clowd[0].localPosition.x <= -2000)
        {
            Clowd[0].localPosition = new Vector3(2000, 500, 0);
        }
        Clowd[1].Translate(Vector3.right * -BackGroundSpeed * 0.2f * Time.deltaTime);
        if (Clowd[1].localPosition.x <= -2000)
        {
            Clowd[1].localPosition = new Vector3(2000, 500, 0);
        }

        TitlePlayer.SetBool("isMove", true);
    }
}
