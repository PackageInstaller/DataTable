using UnityEngine;

namespace GameLogic.UI;

public class DynamicFadeHPBar : MonoBehaviour
{
	private static readonly float _HP_FADE_SECONDS = 1f;

	public UI2DSprite uiSPrite_bar;

	public UI2DSprite uiSPrite_fade;

	private float _nowPhase = 1f;

	private float _fadeStartPhase = 1f;

	private float _timeFadeStart;

	public float NowPhase => _nowPhase;

	private void Update()
	{
		if (_timeFadeStart != 0f)
		{
			if (Time.realtimeSinceStartup - _timeFadeStart >= _HP_FADE_SECONDS)
			{
				_timeFadeStart = 0f;
				uiSPrite_fade.fillAmount = _nowPhase;
				return;
			}
			float value = Time.realtimeSinceStartup - _timeFadeStart / _HP_FADE_SECONDS;
			value = Mathf.Clamp(value, 0f, 1f);
			value = Mathf.Lerp(_fadeStartPhase, _nowPhase, value);
			uiSPrite_fade.fillAmount = value;
		}
	}

	public void UpdatePhase(float in_phase)
	{
		float num = Mathf.Clamp(in_phase, 0f, 1f);
		if (num != _nowPhase)
		{
			_fadeStartPhase = _nowPhase;
			_nowPhase = num;
			_timeFadeStart = Time.realtimeSinceStartup;
			uiSPrite_bar.fillAmount = num;
			uiSPrite_fade.fillAmount = _fadeStartPhase;
		}
	}
}
