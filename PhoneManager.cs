using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PhoneManager : MonoBehaviour
{
    private Rigidbody2D rb;
    public int ThrowPower;//
    public int phonePower;//
    public bool SuccesTapped = false;
    private bool NowTap;
    public float YPower;
    public int SuccessDownPower;
    public int MissDownPower;
    public int UpPower;
    private Vector2 Bound;
    public int ComboCounter;
    public int MaxCombo;
    public bool MissTapped = false;
    private bool IsPause;
    private float delaytapTime = 0.5f;
    public Animator SlideInanimation;
    public Animator Phone;
    public Animator SucBound;
    public Animator MisBound;
    public Animator End;
    public TextMeshProUGUI ComboText;
    public TextMeshProUGUI TravelText;
    public Image placeImage;
    public Image ResultPlaceImage;
    public TextMeshProUGUI WorldLapText;
    //public TextMeshProUGUI WorldCountText;
    public TextMeshProUGUI ResultTravelText;
    //public TextMeshProUGUI ResultPlaceText;
    public TextMeshProUGUI ResultWorldCountText;
    private string DistancedTraveleStr0;
    private string DistancedTraveleStr1;
    private string DistancedTraveleStr2;
    private string DistancedTraveleStr3;
    private string DistancedTraveleStr4;
    private string DistancedTraveleStr5;
    private string ComboStr0;
    private string ComboStr1;
    private string WorldLapStr0;
    private string WorldLapStr1;
    private int PlaceNum;
    public float delayResultTime = 1f;
    public float DistancedTravele;
    public float DistancedTraveleS;
    public float m_Tap = 1f;
    public float BackGroundSpeed;
    public float TapBool;
    public float RollingSpeed;
    private int WorldCount;
    public AudioClip waterSE1;
    public AudioClip waterSE2;
    public AudioClip waterSE3;
    public AudioClip[] BGM;
    private AudioSource audioSource;
    private int SEnum;
    private int BGMnum;

    public Image[] BackGroundI;
    public RectTransform[] SeaT;
    public RectTransform[] BackGroundT;
    //public int Backbool0 = 1;
    //public int Backbool1 = 1;
    //public int Backbool2 = 1;

    public Sprite[] PlaceImage;
    public Sprite[] Sprites;
    public GameObject[] pal_cha;
    public GameObject WindParticle;

    public GameObject PausePanel;
    public GameObject PauseObject;
    public GameObject TapEffect;
    private bool endGame = false;
    public GameObject TapLine;
    public GameObject BoundLine;

    public GameObject ComboObject;
    public GameObject TravelObject;
    public GameObject PlaceObject;
    public GameObject WorldLapObject;

    // Start is called before the first frame update
    void Start()
    {
        TapLine.gameObject.SetActive(true);
        BoundLine.gameObject.SetActive(true);
        phonePower = (KasenjikiPlayer.rarity * 20) + 20;
        PhoneColor();
        ThrowPower = PowerMeter.TPower;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = BGM[0];
        audioSource.Play();
        rb = this.GetComponent<Rigidbody2D>();
        YPower = 100 + phonePower + ThrowPower;
        Vector2 Firstforce = new Vector2(0, YPower);
        rb.AddForce(Firstforce);
        if (phonePower + ThrowPower <= 75)
        {
            //DistancedTraveleStr = "0";
            PlaceNum = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(YPower <= 90/* || phonePower + ThrowPower <= 75*/)
        {//跳ねる力が90以下か、スマホの力と投擲力の合計が75以下でドボン
            endGame = true;
            if (SEnum == 0)
            {
                SEManager.instance.SE(waterSE2);
                SEnum++; 
            }
            ResultTravelText.text = "<sprite=" + DistancedTraveleStr5 + ">" + "<sprite=" + DistancedTraveleStr4 + ">" + "<sprite=" + DistancedTraveleStr3 + ">" + " " + "<sprite=" + DistancedTraveleStr2 + ">" + "<sprite=" + DistancedTraveleStr1 + ">" + "<sprite=" + DistancedTraveleStr0 + ">";
            ResultPlaceImage.sprite = PlaceImage[PlaceNum];
            ResultWorldCountText.text = "<sprite=" + WorldLapStr1 + ">" + "<sprite=" + WorldLapStr0 + ">";
            if (MaxCombo < ComboCounter)
            {
                MaxCombo = ComboCounter;
            }
            WindParticle.SetActive(false);
            if (delayResultTime > 0)
            {
                delayResultTime -= Time.deltaTime;
            }
            else if (delayResultTime < 0)
            {
                if (BGMnum == 0)
                {
                    audioSource.clip = BGM[1];
                    audioSource.Play();
                    BGMnum++;
                }
                ComboObject.SetActive(false);
                TravelObject.SetActive(false);
                PlaceObject.SetActive(false);
                WorldLapObject.SetActive(false);
                PauseObject.SetActive(false);
                SlideInanimation.SetTrigger("SlideIn");
            }
            pal_cha[0].SetActive(false);
            pal_cha[1].SetActive(false);
            pal_cha[2].SetActive(false);
            pal_cha[3].SetActive(false);
        }

        if (!endGame)
        {//ゲーム終了時に関数停止
            Tap();
            BackGround();
            RollPhone();
            WorldLapStr0 = (WorldCount % 10).ToString();//一の位
            WorldLapStr1 = ((WorldCount / 10) % 10).ToString();//十の位
            WorldLapText.text = "<sprite=" + WorldLapStr1 + ">" + "<sprite=" + WorldLapStr0 + ">";
            if (ComboCounter >= 1)
            {
                ComboStr0 = (ComboCounter % 10).ToString();//一の位
                ComboStr1 = ((ComboCounter / 10) % 10).ToString();//十の位
                ComboText.text = "<sprite=" + ComboStr1 + ">" + "<sprite=" + ComboStr0 + ">";
                ComboObject.SetActive(true);
            }
        }
    }

    void PhoneColor()
    {
        if (KasenjikiPlayer.rarity == 1)
        {
            pal_cha[0].SetActive(true);
        }
        else if (KasenjikiPlayer.rarity == 2)
        {
            pal_cha[1].SetActive(true);
        }
        else if (KasenjikiPlayer.rarity == 3)
        {
            pal_cha[2].SetActive(true);
        }
        else if (KasenjikiPlayer.rarity == 4)
        {
            pal_cha[3].SetActive(true);
        }
    }

    void Tap()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit2d = Physics2D.Raycast((Vector2)ray.origin, (Vector2)ray.direction);


            if (hit2d && hit2d.transform.gameObject.tag == "ResumeButton")
            {
                TapLine.gameObject.SetActive(true);
                BoundLine.gameObject.SetActive(true);
                TapEffect.gameObject.SetActive(true);
                GameControl.Instance.ResumeGame();
                IsPause = false;
                PausePanel.gameObject.SetActive(false);
            }
            else if (hit2d && hit2d.transform.gameObject.tag == "RetryButton")
            {
                GameControl.Instance.ResumeGame();
                IsPause = false;
                PausePanel.gameObject.SetActive(false);
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
            }
            else if (hit2d && hit2d.transform.gameObject.tag == "TitleButton")
            {
                GameControl.Instance.ResumeGame();
                IsPause = false;
                PausePanel.gameObject.SetActive(false);
                UnityEngine.SceneManagement.SceneManager.LoadScene("Title");
            }
            else if (hit2d && hit2d.transform.gameObject.tag == "UIObject")
            {
                GameControl.Instance.PauseGame();
                IsPause = true;
                PausePanel.gameObject.SetActive(true);
                TapEffect.gameObject.SetActive(false);
                TapLine.gameObject.SetActive(false);
                BoundLine.gameObject.SetActive(false);
            }
            else if(!IsPause)
            {
                if (!MissTapped)
                {
                    if (SuccesTapped)
                    {//タップ成功ラインでタップ成功
                        SEManager.instance.SE(waterSE1);
                        NowTap = true;
                        YPower -= SuccessDownPower;
                        Debug.Log("Tap!");
                        ComboCounter++;//コンボ数増加
                        rb.velocity = Vector2.zero;
                        Bound = new Vector2(0, YPower * 3f);
                        rb.AddForce(Bound);//タップ成功時のバウンド
                        SucBound.SetTrigger("SucBound");
                        TapBool++;
                        m_Tap++;
                        SuccesTapped = false;
                        MissTapped = true;  //連続タップ制限
                        delaytapTime = 0.5f;
                    }
                    else
                    {//タップ成功ライン外でタップ
                        if (MaxCombo < ComboCounter)
                        {
                            MaxCombo = ComboCounter;
                        }
                        ComboCounter = 0;//コンボリセット
                        ComboObject.SetActive(false);
                    }
                }
            }

        }

        if(delaytapTime > 0)//タップのクールダウン
        {
            delaytapTime -= Time.deltaTime;
        }
        else if (delaytapTime < 0)
        {
            MissTapped = false;
            NowTap = false;
        }
    }

    void BackGround()
    {
        DistancedTraveleS += (float)ThrowPower * (float)phonePower * (0.05f * m_Tap) * Time.deltaTime;
        DistancedTravele += (float)ThrowPower * (float)phonePower * (0.05f * m_Tap) * Time.deltaTime;
        BackGroundSpeed = 0.005f * ((float)ThrowPower * 50 + (float)phonePower * 50) + ((float)TapBool * 0.1f);
        DistancedTraveleStr0 = (DistancedTraveleS % 10).ToString();//一の位
        DistancedTraveleStr1 = ((DistancedTraveleS / 10) % 10).ToString();//十の位
        DistancedTraveleStr2 = ((DistancedTraveleS / 100) % 10).ToString();//百の位
        DistancedTraveleStr3 = ((DistancedTraveleS / 1000) % 10).ToString();//千の位
        DistancedTraveleStr4 = ((DistancedTraveleS / 10000) % 10).ToString();//一万の位
        DistancedTraveleStr5 = (DistancedTraveleS / 100000).ToString();//十万の位
        TravelText.text = "<sprite=" + DistancedTraveleStr5 + ">" + "<sprite=" + DistancedTraveleStr4 + ">" + "<sprite=" + DistancedTraveleStr3 + ">" + " " + "<sprite=" + DistancedTraveleStr2 + ">" + "<sprite=" + DistancedTraveleStr1 + ">" + "<sprite=" + DistancedTraveleStr0 + ">";

        BackGroundT[0].Translate(Vector3.right * BackGroundSpeed * 0.25f * Time.deltaTime);   //X軸方向にスクロール
        SeaT[0].Translate(Vector3.right * BackGroundSpeed * 1.1f * Time.deltaTime);
        //カメラの右端から完全に出たら、左端に瞬間移動
        if (BackGroundT[0].localPosition.x >= 1920)
        {
            BackGroundT[0].localPosition = new Vector3(-3840, 0, 0);
        }
        if (SeaT[0].localPosition.x >= 1920)
        {
            SeaT[0].localPosition = new Vector3(-3840, -660, 0);
        }
        BackGroundT[1].Translate(Vector3.right * BackGroundSpeed * 0.25f * Time.deltaTime);   //X軸方向にスクロール
        SeaT[1].Translate(Vector3.right * BackGroundSpeed * 1.1f * Time.deltaTime);
        //カメラの右端から完全に出たら、左端に瞬間移動
        if (BackGroundT[1].localPosition.x >= 1920)
        {
            BackGroundT[1].localPosition = new Vector3(-3840, 0, 0);
        }
        if (SeaT[1].localPosition.x >= 1920)
        {
            SeaT[1].localPosition = new Vector3(-3840, -660, 0);
        }
        BackGroundT[2].Translate(Vector3.right * BackGroundSpeed * 0.25f * Time.deltaTime);   //X軸方向にスクロール
        SeaT[2].Translate(Vector3.right * BackGroundSpeed * 1.1f * Time.deltaTime);
        //カメラの右端から完全に出たら、左端に瞬間移動
        if (BackGroundT[2].localPosition.x >= 1920)
        {
            BackGroundT[2].localPosition = new Vector3(-3840, 0, 0);
        }
        if (SeaT[2].localPosition.x >= 1920)
        {
            SeaT[2].localPosition = new Vector3(-3840, -660, 0);
        }
        //距離ごとの背景管理

        if (DistancedTravele <= 100)
        {//河川敷
            PlaceNum = 0;
            placeImage.sprite = PlaceImage[0];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 1*/)
            {
                BackGroundI[0].sprite = Sprites[0];
                //Backbool0 = 2;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 1*/)
            {
                BackGroundI[1].sprite = Sprites[0];
                //Backbool1 = 2;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 1*/)
            {
                BackGroundI[2].sprite = Sprites[0];
                //Backbool2 = 2;
            }
        }
        else if(DistancedTravele <= 600)
        {//東京湾
            PlaceNum = 1;
            placeImage.sprite = PlaceImage[1];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[1];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[1];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[1];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 16000)
        {//太平洋
            PlaceNum = 2;
            placeImage.sprite = PlaceImage[2];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[2];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[2];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[2];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 18000)
        {//メキシコ
            PlaceNum = 3;
            placeImage.sprite = PlaceImage[3];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[3];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[3];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[3];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 20000)
        {//フランス
            PlaceNum = 4;
            placeImage.sprite = PlaceImage[4];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[4];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[4];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[4];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 23000)
        {//イギリス
            PlaceNum = 5;
            placeImage.sprite = PlaceImage[5];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[5];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[5];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[5];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 26000)
        {//ノルウェー
            PlaceNum = 6;
            placeImage.sprite = PlaceImage[6];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[6];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[6];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[6];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 36000)
        {//南極
            PlaceNum = 7;
            placeImage.sprite = PlaceImage[7];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[7];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[7];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[7];
                //Backbool2 = 3;
            }
        }
        else if (DistancedTravele <= 41000)
        {//中国
            PlaceNum = 8;
            placeImage.sprite = PlaceImage[8];
            if (BackGroundT[0].localPosition.x <= -1920/* && Backbool0 == 2*/)
            {
                BackGroundI[0].sprite = Sprites[8];
                //Backbool0 = 3;
            }
            if (BackGroundT[1].localPosition.x <= -1920/* && Backbool1 == 2*/)
            {
                BackGroundI[1].sprite = Sprites[8];
                //Backbool1 = 3;
            }
            if (BackGroundT[2].localPosition.x <= -1920/* && Backbool2 == 2*/)
            {
                BackGroundI[2].sprite = Sprites[8];
                //Backbool2 = 3;
            }
        }
        else
        {
            WorldCount++;
            DistancedTravele = 0;
        }
    }

    void RollPhone()
    {
        transform.Rotate(0f, RollingSpeed * Time.deltaTime, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!endGame)
        {//ゲーム終了時に関数停止
            //タップミスによるコンボリセットと強制バウンド
            if (!NowTap)
            {
                SEManager.instance.SE(waterSE3);
                YPower -= MissDownPower;
                if (MaxCombo < ComboCounter)
                {
                    MaxCombo = ComboCounter;
                }
                ComboCounter = 0;
                ComboObject.SetActive(false);
                rb.velocity = Vector2.zero;
                Bound = new Vector2(0, YPower * 3f);
                rb.AddForce(Bound);
                MisBound.SetTrigger("MisBound");
                if (TapBool != 0) { TapBool--; }
                MissTapped = true;
                delaytapTime = 0.5f;
            }

        }
        else
        {
            Phone.SetTrigger("End");
            End.SetTrigger("End");
        }
    }

    void OnTriggerStay2D(Collider2D collison)
    {
        SuccesTapped = true;//タップ成功判定内にいる
    }
    void OnTriggerExit2D(Collider2D collison)
    {
        SuccesTapped = false;//タップ成功判定内にいない
    }
}
