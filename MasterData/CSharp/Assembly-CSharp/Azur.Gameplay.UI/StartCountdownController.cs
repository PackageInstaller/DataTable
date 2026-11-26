using System;
using AK.Wwise;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class StartCountdownController : MonoBehaviour
{
	[SerializeField]
	private Animation m_Animation;

	[SerializeField]
	private Sprite m_Three;

	[SerializeField]
	private Sprite m_ThreeShadow;

	[SerializeField]
	private Sprite m_Two;

	[SerializeField]
	private Sprite m_TwoShadow;

	[SerializeField]
	private Sprite m_One;

	[SerializeField]
	private Sprite m_OneShadow;

	[SerializeField]
	private float m_PerCountdownDuration = 1f;

	[SerializeField]
	private GameObject m_PreNumberParent;

	[SerializeField]
	private LImage m_PreNumber;

	[SerializeField]
	private LImage m_PreNumberShadow1;

	[SerializeField]
	private LImage m_PreNumberShadow2;

	[SerializeField]
	private GameObject m_NextNumberParent;

	[SerializeField]
	private LImage m_NextNumber;

	[SerializeField]
	private LImage m_NextNumberShadow1;

	[SerializeField]
	private LImage m_NextNumberShadow2;

	[SerializeField]
	private string m_NumberAnim = "";

	[SerializeField]
	private string m_StartAnim = "";

	[SerializeField]
	private string m_CountdownSFX = "Play_SFX_System_UI_RhythmGame_Countdown";

	[SerializeField]
	private string m_StartSFX = "Play_SFX_System_UI_RhythmGame_Start";

	private const int MAX_COUNTDOWN_NUMBER = 3;

	private float m_Timer;

	private int m_CountdownNumber;

	private Action m_OnCountdownEnd;

	private string m_OverrideCountdownSFX;

	private string m_OverrideStartSFX;

	private bool m_IsCounting;

	public void StartCountdown(Action callback, string countdownSFX = null, string startSFX = null)
	{
		m_CountdownNumber = 4;
		m_OnCountdownEnd = callback;
		m_OverrideCountdownSFX = countdownSFX;
		m_OverrideStartSFX = startSFX;
		m_IsCounting = true;
		m_Timer = m_PerCountdownDuration;
		NextNumber();
	}

	public void UpdateCountdown(float dt)
	{
		m_Timer -= dt;
		if (m_Timer <= 0f)
		{
			if (m_CountdownNumber == 0)
			{
				m_IsCounting = false;
				m_OnCountdownEnd?.Invoke();
				m_OnCountdownEnd = null;
				m_OverrideCountdownSFX = null;
				m_OverrideStartSFX = null;
			}
			else
			{
				m_Timer = m_PerCountdownDuration;
				NextNumber();
			}
		}
	}

	private void NextNumber()
	{
		int countdownNumber = m_CountdownNumber;
		m_CountdownNumber--;
		SetNumber(countdownNumber, m_CountdownNumber);
		if (m_CountdownNumber == 0)
		{
			m_Animation.Stop();
			m_Animation.Play(m_StartAnim);
			AudioManager.Play(GetAudioName(m_OverrideStartSFX, m_StartSFX), null, null, loadAsync: false);
		}
		else
		{
			m_Animation.Stop();
			m_Animation.Play(m_NumberAnim);
			AudioManager.Play(GetAudioName(m_OverrideCountdownSFX, m_CountdownSFX), null, null, loadAsync: false);
		}
	}

	private static string GetAudioName(string overrideAudio, string defaultAudio)
	{
		if (!string.IsNullOrEmpty(overrideAudio))
		{
			return overrideAudio;
		}
		return defaultAudio;
	}

	private void SetNumber(int pre, int next)
	{
		var (sprite, sprite2) = GetNumber(pre);
		var (sprite3, sprite4) = GetNumber(next);
		if (!sprite)
		{
			m_PreNumberParent.gameObject.SetActive(value: false);
		}
		else
		{
			m_PreNumberParent.gameObject.SetActive(value: true);
			m_PreNumber.sprite = sprite;
			m_PreNumberShadow1.sprite = sprite2;
			m_PreNumberShadow2.sprite = sprite2;
		}
		if (!sprite3)
		{
			m_NextNumberParent.gameObject.SetActive(value: false);
			return;
		}
		m_NextNumberParent.gameObject.SetActive(value: true);
		m_NextNumber.sprite = sprite3;
		m_NextNumberShadow1.sprite = sprite4;
		m_NextNumberShadow2.sprite = sprite4;
	}

	private (Sprite, Sprite) GetNumber(int number)
	{
		return number switch
		{
			3 => (m_Three, m_ThreeShadow), 
			2 => (m_Two, m_TwoShadow), 
			1 => (m_One, m_OneShadow), 
			_ => (null, null), 
		};
	}
}
