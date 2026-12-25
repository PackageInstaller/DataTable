using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainSpineUIController : UIControllerBase
{
	private List<string> m_totalAnimationNames = new List<string> { "Normale_firm", "Normale_happy", "Normale_sad" };

	private List<string> m_canPlayAnimationNames = new List<string>();

	private SimulationGameOperateInfo m_operateInfo;

	private ConfigDataSimulationGameTuneTitleInfo m_tuneConfig;

	private int m_nextWordVoiceIndex;

	private bool m_isWordEnd;

	private float m_playTotalTime;

	private float m_duration;

	private bool m_isVoiceEnd;

	private bool m_isEnd;

	private bool m_isPlaying;

	private bool m_isSliderCb;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_spineWrap;

	[AutoBind("./SpineDummy/cat", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_spineCat;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_textStateCtrl;

	[AutoBind("./Dialog/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public ActiveText m_activeText;

	public event Action EventOnPerformanceEnd;

	public event Action EventOnSliderChange;

	public void ShowActor()
	{
		m_spineWrap.gameObject.SetActive(value: true);
	}

	public void ShowDialog(SimulationGameOperateInfo p1)
	{
		int p2 = 2000;
		if (p1.PlayedTuneTitleIds.Count > 0)
		{
			p2 = SimulationGameUtility.GetPlayTuneId(p1.PlayedTuneTitleIds);
		}
		ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(p2);
		if (configDataSimulationGameTuneTitleInfo != null)
		{
			ShowDialog(configDataSimulationGameTuneTitleInfo);
			m_operateInfo = p1;
		}
	}

	public void ShowDialog(ConfigDataSimulationGameTuneTitleInfo p1)
	{
		m_operateInfo = null;
		m_isPlaying = true;
		m_tuneConfig = p1;
		m_nextWordVoiceIndex = 0;
		m_duration = p1.TotalTime;
		m_playTotalTime = 0f;
		m_isVoiceEnd = false;
		m_isEnd = false;
		m_isSliderCb = false;
		SpineRandomPlayAni();
		PlayNextWordVoice();
	}

	public void Hide()
	{
		m_isPlaying = false;
		if (m_spineWrap != null)
		{
			m_spineWrap.Stop(0.2f);
			m_spineWrap.gameObject.SetActive(value: false);
		}
		if (m_activeText != null)
		{
			m_activeText.Finish();
			m_activeText.gameObject.SetActive(value: false);
		}
		m_textStateCtrl.SetToUIStateExtra("Close", p2: true);
	}

	public void OnUpdate(float p1)
	{
		if (m_isEnd || !m_isPlaying)
		{
			return;
		}
		m_playTotalTime += p1;
		if (m_isWordEnd && m_isVoiceEnd && m_nextWordVoiceIndex < m_tuneConfig.WorldVoiceIds.Count)
		{
			PlayNextWordVoice();
		}
		if (m_playTotalTime >= m_duration && m_isWordEnd && m_isVoiceEnd && m_nextWordVoiceIndex >= m_tuneConfig.WorldVoiceIds.Count)
		{
			m_isEnd = true;
			EventOnPerformanceEnd?.Invoke();
		}
		if (m_playTotalTime >= m_duration - 2f && !m_isSliderCb)
		{
			m_isSliderCb = true;
			if (m_operateInfo != null && m_operateInfo.IncFamePoints > 0)
			{
				EventOnSliderChange?.Invoke();
			}
		}
	}

	public float GetPerformanceProgress()
	{
		if (m_duration <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(m_playTotalTime / m_duration);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_spineWrap.InitSpine(m_spineCat);
	}

	private void PlayNextWordVoice()
	{
		m_isWordEnd = true;
		m_isVoiceEnd = true;
		if (m_activeText != null)
		{
			m_activeText.Finish();
			m_activeText.gameObject.SetActive(value: false);
		}
		while (m_nextWordVoiceIndex < m_tuneConfig.WorldVoiceIds.Count)
		{
			ConfigDataSimulationGameTuneWorldVoiceInfo configDataSimulationGameTuneWorldVoiceInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneWorldVoiceInfo(m_tuneConfig.WorldVoiceIds.get_Item(m_nextWordVoiceIndex++));
			if (configDataSimulationGameTuneWorldVoiceInfo == null)
			{
				continue;
			}
			if (m_activeText != null && !string.IsNullOrEmpty(configDataSimulationGameTuneWorldVoiceInfo.Word))
			{
				m_textStateCtrl.SetToUIStateExtra("Show");
				m_activeText.gameObject.SetActive(value: true);
				m_activeText.PlaySpeed(configDataSimulationGameTuneWorldVoiceInfo.Word, m_tuneConfig.WordSpeed);
				if (m_tuneConfig.WordSpeed > 0)
				{
					m_isWordEnd = false;
					m_activeText.m_actionOnFinish = OnWordEnd;
				}
				else
				{
					m_activeText.Finish();
				}
			}
			m_isVoiceEnd = false;
			if (string.IsNullOrEmpty(configDataSimulationGameTuneWorldVoiceInfo.Voice) || AudioPlayUtility.PlaySpeechSound(configDataSimulationGameTuneWorldVoiceInfo.Voice, OnVoiceEnd) == 0)
			{
				m_isVoiceEnd = true;
			}
			break;
		}
	}

	private void OnWordEnd()
	{
		m_isWordEnd = true;
	}

	private void OnVoiceEnd()
	{
		m_isVoiceEnd = true;
	}

	private void OnAnimationEnd()
	{
		SpineRandomPlayAni();
	}

	private void SpineRandomPlayAni()
	{
		if (!(m_spineWrap == null))
		{
			if (m_canPlayAnimationNames.Count < 1)
			{
				m_canPlayAnimationNames.AddRange(m_totalAnimationNames);
			}
			int index = UnityEngine.Random.Range(0, m_canPlayAnimationNames.Count);
			m_spineWrap.Play(m_canPlayAnimationNames.get_Item(index), 0.2f, p3: false, OnAnimationEnd);
			m_canPlayAnimationNames.RemoveAt(index);
		}
	}
}
