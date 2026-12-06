using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

public class UIVisualEffect : MonoBehaviour
{
	public EnumVisualEffectType Type;

	public AssetPath UePath;

	public float Delay;

	private CommonEffect _effect;

	private float _effectRequestPlayTime;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
		if (Type == EnumVisualEffectType.Auto)
		{
			PlayEffect();
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
	}

	private void Update()
	{
		if (_effectRequestPlayTime != 0f && Time.realtimeSinceStartup - _effectRequestPlayTime >= Delay)
		{
			_effectRequestPlayTime = 0f;
			doPlay();
		}
	}

	public void PlayEffect()
	{
		_effectRequestPlayTime = Time.realtimeSinceStartup;
	}

	private void doPlay()
	{
		if (_effect == null)
		{
			_effect = GLMisc.PlayUIEffect(UePath.Path, transform, in_fullPath: true);
			return;
		}
		NGUITools.SetActive(_effect.gameObject, state: false);
		NGUITools.SetActive(_effect.gameObject, state: true);
	}

	private void callback_EffectDestroy(CommonEffect in_effect)
	{
		if (_effect == in_effect)
		{
			_effect = null;
		}
	}
}
