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

	private float m_playTotalTime;

	private float m_duration;

	private bool m_isVoiceEnd;

	private bool m_isEnd;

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

	public void ShowDialog(SimulationGameOperateInfo _1)
	{
		m_operateInfo = _1;
		int num = 2000;
		if (_1.PlayedTuneTitleIds.Count > 0)
		{
			num = SimulationGameUtility.GetPlayTuneId(_1.PlayedTuneTitleIds);
		}
		ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(num);
		if (configDataSimulationGameTuneTitleInfo != null)
		{
			string word = configDataSimulationGameTuneTitleInfo.Word;
			float num2 = configDataSimulationGameTuneTitleInfo.WordSpeed;
			m_duration = configDataSimulationGameTuneTitleInfo.TotalTime;
			m_playTotalTime = 0f;
			m_isVoiceEnd = false;
			m_isEnd = false;
			m_isSliderCb = false;
			SpineRandomPlayAni();
			if (m_activeText != null && !string.IsNullOrEmpty(word))
			{
				m_textStateCtrl.SetToUIStateExtra("Show");
				m_activeText.PlaySpeed(word, num2);
				m_activeText.gameObject.SetActive(value: true);
			}
			AudioPlayUtility.PlaySpeechSound(configDataSimulationGameTuneTitleInfo.Voice, OnVoiceEnd);
		}
	}

	public void Hide()
	{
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
		m_textStateCtrl.SetToUIStateExtra("Close", true);
	}

	public void OnUpdate(float _1)
	{
		if (m_isEnd || m_operateInfo == null)
		{
			return;
		}
		m_playTotalTime += _1;
		if (m_playTotalTime >= m_duration && m_isVoiceEnd)
		{
			m_isEnd = true;
			EventOnPerformanceEnd?.Invoke();
		}
		if (m_playTotalTime >= m_duration - 2f && !m_isSliderCb)
		{
			m_isSliderCb = true;
			if (m_operateInfo.IncFamePoints > 0)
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
			m_spineWrap.Play(m_canPlayAnimationNames.get_Item(index), 0.2f, _1: false, OnAnimationEnd);
			m_canPlayAnimationNames.RemoveAt(index);
		}
	}
}
