using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterDialogUIController : UIControllerBase
{
	public enum DialogShowState
	{
		All,
		List,
		Break,
		OverView,
		HomeDailyLike,
		HomeDailyNormal,
		HomeDailyDislike
	}

	private float m_curTime;

	private DialogShowState m_showState;

	private int m_charShowId;

	private uint m_currentVoicePlayingID;

	private int m_performanceIndex;

	private int m_heroPerformanceId;

	private readonly List<ConfigDataCharacterPerformanceInfo> m_characterPerformanceInfoList = new List<ConfigDataCharacterPerformanceInfo>();

	private FlatActorWrap m_flatActorWrap;

	private bool m_canPlay = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wordGo;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrImage;

	public bool IsRight { get; set; }

	public bool CanPlay => m_canPlay;

	public void InitDialog(int p1, DialogShowState p2, FlatActorWrap p3, bool p4 = false)
	{
		m_showState = p2;
		m_charShowId = p1;
		m_flatActorWrap = p3;
		UpdatePerformatceInfo(p1, p2, p4);
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		m_currentVoicePlayingID = 0u;
		StopAllCoroutines();
		m_canPlay = true;
		m_wordGo.SetActiveSafely(p2: false);
	}

	public void StopPerformace()
	{
		StopAllCoroutines();
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		m_canPlay = true;
		m_wordGo.SetActiveSafely(p2: false);
	}

	private void OnDisable()
	{
		StopPerformace();
	}

	public float PlayOneRandomPerformance(bool p1 = true)
	{
		if (m_flatActorWrap == null)
		{
			Debug.LogError("PlayOneRandomPerformance m_spineGraphic is null.");
			return 0f;
		}
		if (!m_canPlay)
		{
			Debug.Log("PlayOneRandomPerformance is Play");
			return 0f;
		}
		if (m_characterPerformanceInfoList.Count == 0)
		{
			UpdatePerformatceInfo(m_charShowId, m_showState);
		}
		int num = 0;
		if (m_characterPerformanceInfoList.Count > 0)
		{
			int num2 = 0;
			do
			{
				num = UnityEngine.Random.Range(0, m_characterPerformanceInfoList.Count);
				if (num2++ > 100)
				{
					Debug.LogError("in PlayOneRandomPerformance ,Check excel , there is no animation can be used");
					return 0f;
				}
			}
			while (!CanPlayRandomHeroPerformancesIndex(num));
			ShowState(p1: true);
			gameObject.SetActiveSafely(p2: true);
			SetBgAndTextActive(p1);
			PlayAnimation(num);
			PlayVoice(num);
			float num3 = ShowWord(num);
			m_canPlay = false;
			StopAllCoroutines();
			StartCoroutine(CloseWordPanel(num3));
			return num3;
		}
		return 0f;
	}

	public float PlayOnePerformance(ConfigDataCharacterPerformanceInfo p1)
	{
		if (m_flatActorWrap == null || p1 == null)
		{
			Debug.LogError("PlayOneRandomPerformance m_spineGraphic is null.");
			return 0f;
		}
		ShowState(p1: true);
		gameObject.SetActiveSafely(p2: true);
		PlayAnimation(p1.Animation);
		PlayVoice(p1.Voice);
		float num = ShowWord(p1.WordStrKey);
		StopAllCoroutines();
		StartCoroutine(CloseWordPanel(num));
		return num;
	}

	public void SetBgAndTextActive(bool p1)
	{
		m_text.SetActiveSafely(p1);
		m_arrImage.SetActiveSafely(p1);
		m_bgImage.SetActiveSafely(p1);
	}

	private void ShowState(bool p1, Action p2 = null)
	{
		string p3 = "Show";
		if (!p1)
		{
			p3 = "Close";
		}
		if (m_showState == DialogShowState.All)
		{
			if (IsRight)
			{
				p3 = "ShowRight";
				if (!p1)
				{
					p3 = "CloseRight";
				}
			}
			else
			{
				p3 = "ShowLeft";
				if (!p1)
				{
					p3 = "CloseLeft";
				}
			}
		}
		m_wordGo.SetToUIStateExtra(p3, p2: false, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private IEnumerator CloseWordPanel(float p1)
	{
		m_curTime = 0f;
		while (m_curTime <= p1)
		{
			if (!m_wordGo.gameObject.activeSelf)
			{
				m_canPlay = true;
				yield break;
			}
			yield return null;
			m_curTime += Time.deltaTime;
			CheckCanPlay();
		}
		while (m_currentVoicePlayingID != 0)
		{
			m_curTime += Time.deltaTime;
			CheckCanPlay();
			yield return null;
		}
		ShowState(p1: false, () =>
		{
			m_canPlay = true;
			m_wordGo.SetActiveSafely(p2: false);
		});
	}

	private void CheckCanPlay()
	{
		if (m_curTime > 2.5f)
		{
			m_canPlay = true;
		}
	}

	private bool CanPlayRandomHeroPerformancesIndex(int p1)
	{
		return true;
	}

	private void UpdatePerformatceInfo(int p1, DialogShowState p2, bool p3 = true)
	{
		m_characterPerformanceInfoList.Clear();
		if (!p3)
		{
			return;
		}
		int performanceId = GetPerformanceId(p1, p2);
		ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(performanceId);
		if (configDataPerformanceInfo == null || configDataPerformanceInfo.CharacterPerformances_ID.Count == 0)
		{
			return;
		}
		foreach (int item in configDataPerformanceInfo.CharacterPerformances_ID)
		{
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(item);
			if (configDataCharacterPerformanceInfo != null)
			{
				m_characterPerformanceInfoList.Add(configDataCharacterPerformanceInfo);
			}
		}
	}

	private int GetPerformanceId(int p1, DialogShowState p2)
	{
		int result = 0;
		switch (p2)
		{
		case DialogShowState.All:
		case DialogShowState.List:
		case DialogShowState.Break:
		case DialogShowState.OverView:
		{
			if (p1 == 0)
			{
				return 0;
			}
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1);
			if (configDataCharacterShowInfo == null)
			{
				Debug.LogError("In UpdatePerformatceInfo , Character info is null !");
				return 0;
			}
			switch (p2)
			{
			case DialogShowState.All:
			case DialogShowState.OverView:
				result = configDataCharacterShowInfo.PerfermanceId;
				break;
			case DialogShowState.Break:
				result = configDataCharacterShowInfo.BreakPerfermanceId;
				break;
			}
			break;
		}
		case DialogShowState.HomeDailyLike:
		case DialogShowState.HomeDailyNormal:
		case DialogShowState.HomeDailyDislike:
		{
			ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(p1);
			if (configDataHomeCharacterGiveGiftInfo == null)
			{
				Debug.LogError("In UpdatePerformatceInfo , HomeCharacterGiveGiftInfo is null !");
				return 0;
			}
			switch (p2)
			{
			case DialogShowState.HomeDailyLike:
				result = configDataHomeCharacterGiveGiftInfo.EnjoyPerformance;
				break;
			case DialogShowState.HomeDailyNormal:
				result = configDataHomeCharacterGiveGiftInfo.NormalPerformance;
				break;
			case DialogShowState.HomeDailyDislike:
				result = configDataHomeCharacterGiveGiftInfo.DislikePerformance;
				break;
			}
			break;
		}
		}
		return result;
	}

	protected override void OnBindFiledsCompleted()
	{
	}

	public float PlayAnimation(int p1)
	{
		if (p1 < 0 || m_characterPerformanceInfoList.Count <= p1)
		{
			Debug.LogError($"PlayAnimation invlaid idx: {p1}");
			return 0f;
		}
		if (m_flatActorWrap != null && !string.IsNullOrEmpty(m_characterPerformanceInfoList.get_Item(p1).Animation))
		{
			PlayAnimation(m_characterPerformanceInfoList.get_Item(p1).Animation);
		}
		return 0f;
	}

	public void PlayAnimation(string p1)
	{
		if (m_flatActorWrap != null)
		{
			m_flatActorWrap.Play(p1, 0.2f);
		}
	}

	public void PlayVoice(int p1)
	{
		if (p1 < 0 || m_characterPerformanceInfoList.Count <= p1)
		{
			Debug.LogError($"PlayVoice invalid idx: {p1}");
		}
		else
		{
			PlayVoice(m_characterPerformanceInfoList.get_Item(p1).Voice);
		}
	}

	public void PlayVoice(string p1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		if (!string.IsNullOrEmpty(p1))
		{
			uint voicePlayingID = 0u;
			voicePlayingID = AudioPlayUtility.PlaySpeechSound(p1, () =>
			{
				OnVoiceEnd(voicePlayingID);
			});
			m_currentVoicePlayingID = voicePlayingID;
		}
	}

	private void OnVoiceEnd(uint p1)
	{
		if (p1 == m_currentVoicePlayingID)
		{
			m_currentVoicePlayingID = 0u;
		}
	}

	private float ShowWord(int p1)
	{
		if (p1 < 0 || m_characterPerformanceInfoList.Count <= p1)
		{
			Debug.LogError($"ShowWords invlaid idx: {p1}");
			return 0f;
		}
		return ShowWord(m_characterPerformanceInfoList.get_Item(p1).WordStrKey);
	}

	private float ShowWord(string p1)
	{
		string text = ConfigDataUtils._0024Shb(p1);
		m_text.text = text;
		return Math.Max(4f, (float)m_text.text.Length * 0.2f);
	}
}
