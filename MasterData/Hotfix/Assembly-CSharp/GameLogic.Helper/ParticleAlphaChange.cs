using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Helper;

public class ParticleAlphaChange : MonoBehaviour
{
	private Dictionary<ParticleSystem, float> _dictParticleAlphaOri = new Dictionary<ParticleSystem, float>();

	private float _multiFrom;

	private float _multiTo;

	private float _timeLength;

	private float _timeBegin;

	private void Awake()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].main.startColor.mode == ParticleSystemGradientMode.Color)
			{
				_dictParticleAlphaOri.Add(componentsInChildren[i], componentsInChildren[i].main.startColor.color.a);
			}
		}
	}

	private void Update()
	{
		if (_timeBegin == 0f || _dictParticleAlphaOri.Count == 0)
		{
			return;
		}
		float num = (GLMisc.GetFrameTime() - _timeBegin) / _timeLength;
		if (num < 1f)
		{
			foreach (KeyValuePair<ParticleSystem, float> item in _dictParticleAlphaOri)
			{
				float a = Mathf.Lerp(_multiFrom, _multiTo, num) * item.Value;
				ParticleSystem.MainModule main = item.Key.main;
				main.startColor = new Color(main.startColor.color.r, main.startColor.color.g, main.startColor.color.b, a);
			}
			return;
		}
		_timeBegin = 0f;
		foreach (KeyValuePair<ParticleSystem, float> item2 in _dictParticleAlphaOri)
		{
			ParticleSystem.MainModule main2 = item2.Key.main;
			main2.startColor = new Color(main2.startColor.color.r, main2.startColor.color.g, main2.startColor.color.b, item2.Value * _multiTo);
		}
	}

	private void OnDisable()
	{
		_timeBegin = 0f;
	}

	public void SetChange(float in_multiFrom, float in_multiTo, float in_timeLength)
	{
		if (!(in_timeLength <= 0f))
		{
			_multiFrom = in_multiFrom;
			_multiTo = in_multiTo;
			_timeLength = in_timeLength;
			_timeBegin = GLMisc.GetFrameTime();
		}
	}
}
