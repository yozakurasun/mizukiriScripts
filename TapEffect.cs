using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapEffect : MonoBehaviour
{
    public GameObject Effect = null;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 5.0f));
            // 指定したエフェクトを作成
            GameObject go = (GameObject)Instantiate(Effect, pos, Quaternion.identity);

            // エフェクトを消す
            Destroy(go, 0.6f);
        }
    }
}
