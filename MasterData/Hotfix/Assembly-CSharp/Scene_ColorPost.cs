using Framework.Helper;
using Framework.Signal;
using UnityEngine;

[ExecuteInEditMode]
public class Scene_ColorPost : MonoBehaviour
{
	public bool _Open;

	public float _Hue;

	public float _Saturation;

	public float _Intensity;

	private void Start()
	{
		Singleton<SignalManager>.Get().Find<Signal_EffectSetSceneColor>()?.Invoke(_Hue, _Saturation, _Intensity);
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}
}
