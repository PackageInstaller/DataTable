using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using UnityEngine;

public class MagicDyeColor : MonoBehaviour
{
	public enum ParamType
	{
		Hue,
		Saturation,
		Intensity
	}

	[Serializable]
	public class ParamItem
	{
		public ParamType type;

		public float value;
	}

	public string alias;

	public int priority;

	public float startFadeTime;

	public float endFadeTime;

	public (ParamType, float) item;

	private float _timePass = -1f;

	private bool _isOn;

	public List<ParamItem> paramInfos = new List<ParamItem>();

	private void OnEnable()
	{
		_isOn = true;
		_timePass = 0f;
		if (alias.IsNullOrEmpty())
		{
			alias = gameObject.name;
		}
		Singleton<SignalManager>.Get().Find<Signal_EffectSetSceneColorNormal>()?.Invoke(isOpen: true, this);
	}

	private void OnDisable()
	{
		_isOn = false;
		_timePass = 0f;
	}

	public void Tick(float deltaTime)
	{
		if (!(_timePass < 0f))
		{
			_timePass += deltaTime;
			if (_isOn && _timePass >= startFadeTime)
			{
				_timePass = -1f;
			}
			else if (!_isOn && _timePass >= endFadeTime)
			{
				_timePass = -1f;
				Singleton<SignalManager>.Get().Find<Signal_EffectSetSceneColorNormal>()?.Invoke(isOpen: false, this);
			}
		}
	}

	public float? GetParam(ParamType type, float total)
	{
		ParamItem paramItem = paramInfos.Find((ParamItem x) => x.type == type);
		if (paramItem != null)
		{
			float value = paramItem.value;
			float value2;
			if (_isOn)
			{
				float t = 1f;
				if (_timePass >= 0f)
				{
					t = _timePass / startFadeTime;
				}
				value2 = Mathf.Lerp(total, value, t);
			}
			else
			{
				float t2 = 1f;
				if (_timePass >= 0f)
				{
					t2 = _timePass / endFadeTime;
				}
				value2 = Mathf.Lerp(value, total, t2);
			}
			return value2;
		}
		return null;
	}
}
