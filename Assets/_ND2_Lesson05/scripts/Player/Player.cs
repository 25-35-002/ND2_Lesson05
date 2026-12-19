using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー
/// -----------------------------------------------------------
/// ・操作方法
/// 　　-WASD：上下左右に移動
/// 　　-マウス：向きを変える（マウスの方向を見る）
/// 　　-左クリック：ショット
///
/// ・敵との接触で「死ぬ」
/// </summary>
public class Player : MonoBehaviour
{
    [Header("* * * 移動速度 * * *")]
    [SerializeField] private float _moveSpeed = 5.0f; //移動速度

    private Vector3 _moveVector = new Vector3(0, 0, 0);

    [Header("* * * 振り向き設定 * * *")]
    [SerializeField] private Transform _lookTarget; //向くターゲット

    [Header("* * * ショット設定 * * *")]
    [SerializeField] private GameObject _bulletprefab;
    [SerializeField] private Transform _shotPointL; //左の発射位置
    [SerializeField] private Transform _shotPointR; //右の発射位置
    [SerializeField] private float _shotpower;

    [Header("* * * エフェクト設定 * * *")]
    [SerializeField] private GameObject _shotFlashPrefab;

    [Header("* * * 音源設定 * * *")]
    [SerializeField] private AudioClip _shotSound;

    private PostProcesMnager _PostProcesMnager;

    void Start()
    {
        _PostProcesMnager =
            GameObject.FindAnyObjectByType<PostProcesMnager>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement(); //移動の実行

        LookAt();

        Shot();

    }

    public void Movement()
    {
        _moveVector = new Vector3(0, 0, 0);

        if (Keyboard.current.wKey.IsPressed())
        {
            _moveVector = new Vector3(0, 0, 1);
        }

        if (Keyboard.current.aKey.IsPressed())
        {
            _moveVector = new Vector3(-1, 0, 0);
        }

        if (Keyboard.current.sKey.IsPressed())
        {
            _moveVector = new Vector3(0, 0, -1);
        }

        if (Keyboard.current.dKey.IsPressed())
        {
            _moveVector = new Vector3(1, 0, 0);
        }

        //移動
        transform.Translate(_moveVector * _moveSpeed * Time.deltaTime, Space.World);

        //移動ベクトルの可視化
        Debug.DrawRay(transform.position, _moveVector, Color.green, 0, false);
    }

    /// <summary>
    /// 方向を向くメソッド
    /// </summary>
    public void LookAt()
    {
        //振り向く
        transform.LookAt(_lookTarget, Vector3.up);

        //向きベクトルの可視化
        Debug.DrawRay(transform.position, transform.forward, Color.blue, 0, false);
    }

    /// <summary>
    /// 攻撃メソッド
    /// </summary>
    /// <summary>
    /// 攻撃メソッド
    /// </summary>
    public void Shot()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //左の銃
            GameObject bulletL = Instantiate(_bulletprefab, _shotPointL.position, _shotPointL.rotation);

            Rigidbody bulletRbL = bulletL.GetComponent<Rigidbody>();
            bulletRbL.AddForce(_shotPointL.forward * _shotpower, ForceMode.Impulse);

            Destroy(bulletL, 5.0f);

            //右の銃
            GameObject bulletR = Instantiate(_bulletprefab, _shotPointR.position, _shotPointR.rotation);

            Rigidbody bulletRbR = bulletR.GetComponent<Rigidbody>();
            bulletRbR.AddForce(_shotPointR.forward * _shotpower, ForceMode.Impulse);

            Destroy(bulletR, 5.0f);

            //ビネットエフェクトを動かす
            StartCoroutine(VignetteEffect());

            //射撃エフェクトの複製(左)
            GameObject shotFlashL = Instantiate(_shotFlashPrefab, _shotPointL.position, _shotPointL.rotation);
            //射撃エフェクトの複製(右)
            GameObject shotFlashR = Instantiate(_shotFlashPrefab, _shotPointR.position, _shotPointR.rotation);

            Destroy(shotFlashL.gameObject, 0.5f);

            //射撃音の再生
            if (_shotSound != null)
            {
                AudioSource.PlayClipAtPoint(_shotSound, _shotPointL.position);
            }
        }
    }

    private IEnumerator VignetteEffect()
    {
        if (_PostProcesMnager == null)
        {
            Debug.LogError($"_PostProcesMnager を設定してください");
            yield break;     //エラー文を出して終了。
        }

        //ビネットを強くする
        for (float str = 0; str <= 0.5f; str += Time.deltaTime)
        {
            _PostProcesMnager.SetVignetteIntensity(str);
        }

        //待ち時間
        yield return new WaitForSeconds(0.3f);

        //ビネットを弱くする
        for (float str = 0.5f; 0<= str; str -= Time.deltaTime)
        {
            _PostProcesMnager.SetVignetteIntensity(str);
        }
    }
}
