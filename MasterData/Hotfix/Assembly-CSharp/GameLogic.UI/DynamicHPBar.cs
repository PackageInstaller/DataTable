using UnityEngine;

namespace GameLogic.UI;

public class DynamicHPBar : MonoBehaviour
{
	private static readonly float _HP_FADE_SECONDS = 1f;

	public UIPanel uiPanel_hp;

	public UIPanel uiPanel_fade;

	public GameObject uiObj_fadeSlash;

	public float HpMaxPanelClipWidth;

	public float HpMinPanelClipWidth;

	public float HpMaxSlashX;

	public float HpMaxSlashY;

	public float HpMinSlashX;

	public float HpMinSlashY;

	private float _nowHpPhase = 1f;

	private float _showStartPhase = 1f;

	private float _fadeStartTime;

	private void Awake()
	{
		NGUITools.SetActive(uiObj_fadeSlash, state: false);
	}

	private void Update()
	{
		if (_fadeStartTime != 0f)
		{
			if (Time.realtimeSinceStartup - _fadeStartTime >= _HP_FADE_SECONDS)
			{
				_fadeStartTime = 0f;
				updateHpFadeBar(_nowHpPhase);
				NGUITools.SetActive(uiObj_fadeSlash, state: false);
			}
			else
			{
				float value = Time.realtimeSinceStartup - _fadeStartTime / _HP_FADE_SECONDS;
				value = Mathf.Clamp(value, 0f, 1f);
				value = Mathf.Lerp(_showStartPhase, _nowHpPhase, value);
				updateHpFadeBar(value);
			}
		}
	}

	public void UpdateHpPhase(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		if (in_phase != _nowHpPhase)
		{
			_showStartPhase = _nowHpPhase;
			_nowHpPhase = in_phase;
			_fadeStartTime = Time.realtimeSinceStartup;
			updateHpBar(_nowHpPhase);
			updateHpFadeBar(_showStartPhase);
			NGUITools.SetActive(uiObj_fadeSlash, state: true);
			updateFadeSlash(_nowHpPhase);
		}
	}

	private void updateHpBar(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		uiPanel_hp.baseClipRegion = new Vector4(uiPanel_hp.baseClipRegion.x, uiPanel_hp.baseClipRegion.y, Mathf.Lerp(HpMinPanelClipWidth, HpMaxPanelClipWidth, in_phase), uiPanel_hp.baseClipRegion.w);
	}

	private void updateHpFadeBar(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		uiPanel_fade.baseClipRegion = new Vector4(uiPanel_fade.baseClipRegion.x, uiPanel_fade.baseClipRegion.y, Mathf.Lerp(HpMinPanelClipWidth, HpMaxPanelClipWidth, in_phase), uiPanel_fade.baseClipRegion.w);
	}

	private void updateFadeSlash(float in_phase)
	{
		in_phase = Mathf.Clamp(in_phase, 0f, 1f);
		uiObj_fadeSlash.transform.localPosition = new Vector3(Mathf.Lerp(HpMinSlashX, HpMaxSlashX, in_phase), Mathf.Lerp(HpMinSlashY, HpMaxSlashY, in_phase), uiObj_fadeSlash.transform.localPosition.z);
	}
}
