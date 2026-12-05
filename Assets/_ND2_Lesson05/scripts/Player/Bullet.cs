using UnityEngine;

/// <summary>
/// 弾丸クラス
/// -------------------------------------
/// </summary>

public class Bullet : MonoBehaviour
{
    [Header("* * * Effect Settings * * *")]
    public GameObject hitEffectPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MakeRaycast();  //光線の当たり判定を実行
    }

    /// <summary>
    /// 光線による判定を飛ばす
    /// </summary>
    public void MakeRaycast()
    {
        //自分の座標から光線を出す
        Vector3 raypoint = transform.position;

        //飛んでいく方向に向かって光線を出す
        Vector3 rayDirection = GetComponent<Rigidbody>().linearVelocity;

        //次の座標
        Vector3 nextPosition = GetComponent<Rigidbody>().linearVelocity * Time.fixedDeltaTime + transform.position;

        //光線の距離
        float rayDistance = Vector3.Distance(transform.position, nextPosition);

        //Raycastを使って衝突を検知
        bool isHit = Physics.Raycast(raypoint, -rayDirection, out var hit, rayDistance);
        if (isHit == true)
        {
            //もし、衝突を検知したとき...
            if (hit.transform.tag == "Enemy")
            {
                transform.position = hit.transform.position;
            }
        }

        Debug.DrawRay(raypoint, rayDirection.normalized * -rayDistance, Color.black);

    }

    /// <summary>
    /// 衝突判定    
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Enemy")
        {
            Debug.Log($"[Bullet.cs] 敵と接触しました。");

            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1f);

            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}