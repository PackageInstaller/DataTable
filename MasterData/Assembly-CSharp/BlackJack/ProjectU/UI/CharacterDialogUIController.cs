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

	public void InitDialog(int _1, DialogShowState _1, FlatActorWrap _1, bool _1 = false)
	{
		m_showState = _1;
		m_charShowId = _1;
		m_flatActorWrap = _1;
		UpdatePerformatceInfo(_1, _1, _1);
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		m_currentVoicePlayingID = 0u;
		StopAllCoroutines();
		m_canPlay = true;
		m_wordGo.SetActiveSafely(_1: false);
	}

	public void StopPerformace()
	{
		StopAllCoroutines();
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		m_canPlay = true;
		m_wordGo.SetActiveSafely(_1: false);
	}

	private void OnDisable()
	{
		StopPerformace();
	}

	public float PlayOneRandomPerformance(bool _1 = true)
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
			ShowState(true);
			gameObject.SetActiveSafely(_1: true);
			SetBgAndTextActive(_1);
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

	public float PlayOnePerformance(ConfigDataCharacterPerformanceInfo _1)
	{
		if (m_flatActorWrap == null || _1 == null)
		{
			Debug.LogError("PlayOneRandomPerformance m_spineGraphic is null.");
			return 0f;
		}
		ShowState(true);
		gameObject.SetActiveSafely(_1: true);
		PlayAnimation(_1.Animation);
		PlayVoice(_1.Voice);
		float num = ShowWord(_1.WordStrKey);
		StopAllCoroutines();
		StartCoroutine(CloseWordPanel(num));
		return num;
	}

	public void SetBgAndTextActive(bool _1)
	{
		m_text.SetActiveSafely(_1);
		m_arrImage.SetActiveSafely(_1);
		m_bgImage.SetActiveSafely(_1);
	}

	private void ShowState(bool _1, Action _1 = null)
	{
		string text = "Show";
		if (!_1)
		{
			text = "Close";
		}
		if (m_showState == DialogShowState.All)
		{
			if (IsRight)
			{
				text = "ShowRight";
				if (!_1)
				{
					text = "CloseRight";
				}
			}
			else
			{
				text = "ShowLeft";
				if (!_1)
				{
					text = "CloseLeft";
				}
			}
		}
		m_wordGo.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private IEnumerator CloseWordPanel(float _1)
	{
		m_curTime = 0f;
		while (m_curTime <= _1)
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
		ShowState(_1: false, () =>
		{
			m_canPlay = true;
			m_wordGo.SetActiveSafely(_1: false);
		});
	}

	private void CheckCanPlay()
	{
		if (m_curTime > 2.5f)
		{
			m_canPlay = true;
		}
	}

	private bool CanPlayRandomHeroPerformancesIndex(int _1)
	{
		return true;
	}

	private void UpdatePerformatceInfo(int _1, DialogShowState _1, bool _1 = true)
	{
		m_characterPerformanceInfoList.Clear();
		if (!_1)
		{
			return;
		}
		int performanceId = GetPerformanceId(_1, _1);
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

	private int GetPerformanceId(int _1, DialogShowState _1)
	{
		int result = 0;
		switch (_1)
		{
		case DialogShowState.All:
		case DialogShowState.List:
		case DialogShowState.Break:
		case DialogShowState.OverView:
		{
			if (_1 == 0)
			{
				return 0;
			}
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
			if (configDataCharacterShowInfo == null)
			{
				Debug.LogError("In UpdatePerformatceInfo , Character info is null !");
				return 0;
			}
			switch (_1)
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
			ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(_1);
			if (configDataHomeCharacterGiveGiftInfo == null)
			{
				Debug.LogError("In UpdatePerformatceInfo , HomeCharacterGiveGiftInfo is null !");
				return 0;
			}
			switch (_1)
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

	public float PlayAnimation(int _1)
	{
		if (_1 < 0 || m_characterPerformanceInfoList.Count <= _1)
		{
			Debug.LogError($"PlayAnimation invlaid idx: {_1}");
			return 0f;
		}
		if (m_flatActorWrap != null && !string.IsNullOrEmpty(m_characterPerformanceInfoList.get_Item(_1).Animation))
		{
			PlayAnimation(m_characterPerformanceInfoList.get_Item(_1).Animation);
		}
		return 0f;
	}

	public void PlayAnimation(string _1)
	{
		if (m_flatActorWrap != null)
		{
			m_flatActorWrap.Play(_1, 0.2f);
		}
	}

	public void PlayVoice(int _1)
	{
		if (_1 < 0 || m_characterPerformanceInfoList.Count <= _1)
		{
			Debug.LogError($"PlayVoice invalid idx: {_1}");
		}
		else
		{
			PlayVoice(m_characterPerformanceInfoList.get_Item(_1).Voice);
		}
	}

	public void PlayVoice(string _1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		if (!string.IsNullOrEmpty(_1))
		{
			uint voicePlayingID = 0u;
			voicePlayingID = AudioPlayUtility.PlaySpeechSound(_1, () =>
			{
				OnVoiceEnd(voicePlayingID);
			});
			m_currentVoicePlayingID = voicePlayingID;
		}
	}

	private void OnVoiceEnd(uint _1)
	{
		if (_1 == m_currentVoicePlayingID)
		{
			m_currentVoicePlayingID = 0u;
		}
	}

	private float ShowWord(int _1)
	{
		if (_1 < 0 || m_characterPerformanceInfoList.Count <= _1)
		{
			Debug.LogError($"ShowWords invlaid idx: {_1}");
			return 0f;
		}
		return ShowWord(m_characterPerformanceInfoList.get_Item(_1).WordStrKey);
	}

	private float ShowWord(string _1)
	{
		string text = ConfigDataUtils._0024kGb(_1);
		m_text.text = text;
		return Math.Max(4f, (float)m_text.text.Length * 0.2f);
	}
}
