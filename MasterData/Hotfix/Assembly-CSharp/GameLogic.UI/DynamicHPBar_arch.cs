using UnityEngine;

namespace GameLogic.UI;

public class DynamicHPBar_arch : MonoBehaviour
{
	private static readonly float _HP_FADE_SECONDS = 1f;

	public UI2DSprite uiSprite_bg;

	public UI2DSprite uiSprite_fade;

	public UI2DSprite uiSprite_hp;

	private float _nowHpPhase = 1f;

	private float _showStartPhase = 1f;

	private float _timeFadeStart;

	private void Update()
	{
		if (_timeFadeStart != 0f)
		{
			if (Time.realtimeSinceStartup - _timeFadeStart >= _HP_FADE_SECONDS)
			{
				_timeFadeStart = 0f;
				updateHpFadeBar(_nowHpPhase);
				return;
			}
			float value = Time.realtimeSinceStartup - _timeFadeStart / _HP_FADE_SECONDS;
			value = Mathf.Clamp(value, 0f, 1f);
			value = Mathf.Lerp(_showStartPhase, _nowHpPhase, value);
			updateHpFadeBar(value);
		}
	}

	public bool IsUpdateComplete()
	{
		return _timeFadeStart == 0f;
	}

	public void UpdateHpPhase(float in_phase)
	{
		float num = Mathf.Clamp(in_phase, 0f, 1f);
		if (num != _nowHpPhase)
		{
			_showStartPhase = _nowHpPhase;
			_nowHpPhase = num;
			_timeFadeStart = Time.realtimeSinceStartup;
			updateHpBar(_nowHpPhase);
			updateHpFadeBar(_showStartPhase);
		}
	}

	private void updateHpBar(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		uiSprite_hp.fillAmount = in_phase;
	}

	private void updateHpFadeBar(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		uiSprite_fade.fillAmount = in_phase;
	}
}
