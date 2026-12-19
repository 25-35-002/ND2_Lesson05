using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcesMnager : MonoBehaviour
{
    [SerializeField] private Volume _volume;

    private Vignette _vignette;
    //カラーアジャストメント
    private ColorAdjustments _colorAdjustment;

    void Awake()
    {
        if (_volume == null)
        {
            Debug.LogError($"_volume が設定されていません。");
            return;     //エラー文を出して終了
        }
        //
        _volume.profile.TryGet(out _vignette);
    }

    public void SetVignetteIntensity(float value)
    {
        if (_vignette == null)
        {
            Debug.LogError($"vignetteの設定が存在しません。");
            return;     //エラー文を出して終了
        }

        _vignette.intensity.value = value;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}