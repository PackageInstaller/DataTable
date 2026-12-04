using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using TMPro;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class PrologueVideoWindowController : AWindowController
{
	private MonoPrologueVideoWindowController monoData;

	private bool _bgClicked;

	private bool _skipBtnShown;

	private Queue<PrologueVideoConfig> _videoCaptionConfigQueue;

	private PrologueVideoConfig _currentCaptionConfig;

	private Queue<dialogueConfig> _screenDialogueConfigQueue;

	private dialogueConfig _currentDialogueConfig;

	private UITextTyping _typingCom;

	public RectTransform cursorTrans;

	private CanvasGroup _cursorCanvasGroup;

	private TMP_Text _cursorCharacter;

	private const string GlitchTypingCharacters = "ABCDEFGHIGKLMNOPQRSTUVWXYZ,.!@#$%^&*";

	private static readonly Dictionary<int, List<(int, float)>> VocalDefine = new Dictionary<int, List<(int, float)>>
	{
		{
			1,
			new List<(int, float)>
			{
				(1, 3f),
				(2, 5f),
				(3, 3f),
				(4, 2f)
			}
		},
		{
			2,
			new List<(int, float)>
			{
				(5, 2f),
				(6, 8f)
			}
		}
	};

	private Queue<(int, float)> _pendingVocalQueue = new Queue<(int, float)>();

	private float _nextVocalEndTime;

	private int _currentVocalIndex = -1;

	private uint _skipButtonTimer;

	public int SkipWaitTime = 5;

	private int _skipRemainTime;

	private float _videoEndTimeOut = -1f;

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.goScreenDialogue, flag: false);
		_typingCom = monoData.txtMain.GetComponent<UITextTyping>();
		_typingCom.SetOnTypeNewCharacterAction(OnTypeNewCharacter);
		_cursorCanvasGroup = cursorTrans.GetComponent<CanvasGroup>();
		_cursorCharacter = cursorTrans.GetComponentInChildren<TMP_Text>();
		monoData.txtMain.SetText("");
		_cursorCharacter.SetText("");
	}

	protected override void OnClose()
	{
		_skipRemainTime = 0;
		_videoEndTimeOut = -1f;
		StopAllCoroutines();
		ShutdownAudios();
		ShutdownVocal();
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("ConfirmPopupCommonPanelController");
		ModelFacade4All.GetModel<ModelLogin>().PrologueVideoCompleted = true;
		ModelFacade4All.GetModel<ModelLogin>().IsFinishedPrologue = true;
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_PrologueUICompleted();
	}

	protected override void OnShow()
	{
		List<PrologueVideoConfig> dataList = PbConfigManager.GetTables().TbPrologueVideoConfig.DataList;
		_videoCaptionConfigQueue = new Queue<PrologueVideoConfig>((IEnumerable<PrologueVideoConfig>)dataList);
		List<dialogueConfig> list = PbConfigManager.GetTables().TbdialogueConfig.DataList.FindAll((dialogueConfig item) => item.Type == 3);
		list.Sort((dialogueConfig a, dialogueConfig b) =>
		{
			int id;
			if (a.Id != b.Id)
			{
				id = a.Id;
				return id.CompareTo(b.Id);
			}
			id = a.Group;
			return id.CompareTo(b.Group);
		});
		_screenDialogueConfigQueue = new Queue<dialogueConfig>((IEnumerable<dialogueConfig>)list);
		AddUpdate();
		monoData.uiVideoItem.PlayVideo(isLoop: false, hideBgm: false, OnVideoCompleted, OnVideoCompleted, OnStartPlayCallback);
		_skipRemainTime = SkipWaitTime;
		UIUtils.SetActive(monoData.btnSkipAll.gameObject, flag: false);
		UIUtils.SetActive(monoData.goSkipDisabled, flag: false);
		monoData.txtSkipDisabledHint.SetText(33341uL, _skipRemainTime);
		_skipButtonTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnSkipTimerCallback, 0f, SkipWaitTime, 1f);
	}

	protected override void OnHide()
	{
		if (_skipButtonTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_skipButtonTimer);
			_skipButtonTimer = 0u;
		}
		_videoCaptionConfigQueue.Clear();
		_currentCaptionConfig = null;
		RemoveUpdate();
	}

	protected override void OnReset()
	{
	}

	protected override void OnUpdate()
	{
		if (_videoEndTimeOut > 0f && _videoEndTimeOut < Time.time)
		{
			monoData.uiVideoItem.StopVideo();
			OnVideoCompleted();
		}
		double videoTime = monoData.uiVideoItem.GetVideoTime();
		if (_currentCaptionConfig == null && _videoCaptionConfigQueue.Count > 0 && (double)_videoCaptionConfigQueue.Peek().ShowTime < videoTime)
		{
			_currentCaptionConfig = _videoCaptionConfigQueue.Dequeue();
			UpdateCaption(show: true, _currentCaptionConfig.Content);
		}
		if (_currentCaptionConfig != null && videoTime > (double)_currentCaptionConfig.HideTime)
		{
			UpdateCaption(show: false);
			_currentCaptionConfig = null;
		}
		if (_nextVocalEndTime < Time.time)
		{
			ShutdownVocal();
			if (_pendingVocalQueue.Count > 0)
			{
				(int, float) config = _pendingVocalQueue.Dequeue();
				PlayVocal(config);
			}
		}
	}

	private void OnTypeNewCharacter(string text, int characterIndex, bool shouldStop)
	{
		bool flag = false;
		if (!shouldStop && characterIndex != text.Length - 1 && !char.IsWhiteSpace((characterIndex >= 0 && characterIndex < text.Length - 1) ? text.get_Chars(characterIndex - 1) : ' '))
		{
			flag = true;
		}
		if (flag)
		{
			_cursorCanvasGroup.alpha = 1f;
			cursorTrans.position = _typingCom.CalculateCharacterPosition(characterIndex - 1);
			int index = Random.Range(0, "ABCDEFGHIGKLMNOPQRSTUVWXYZ,.!@#$%^&*".Length);
			_cursorCharacter.text = "ABCDEFGHIGKLMNOPQRSTUVWXYZ,.!@#$%^&*".get_Chars(index).ToString();
		}
		else
		{
			_cursorCanvasGroup.alpha = 0f;
		}
	}

	private void OnBgClick()
	{
		_bgClicked = true;
		if (!_skipBtnShown)
		{
			_skipBtnShown = true;
			RefreshSkipBtn();
		}
	}

	private void OnSkipClick()
	{
		if (_skipRemainTime <= 0)
		{
			ConfirmSkip();
		}
	}

	private void ConfirmSkip()
	{
		monoData.uiVideoItem.StopVideo();
		OnVideoCompleted();
	}

	private void CancelSkip()
	{
		BgmManager.Instance.ResumeBGM();
		monoData.uiVideoItem.ResumeVideo();
	}

	private void OnStartPlayCallback()
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_PrologueVideoStart();
		AudioManager.Instance.PostBGMEvent("play_BGM_prologue_CG");
		AudioManager.Instance.PostVFXEvent("play_SFX_prologue_CG");
		_videoEndTimeOut = Time.time + (float)monoData.uiVideoItem.GetVideoLength() + 1f;
	}

	private void OnVideoCompleted()
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_PrologueVideoCompleted();
		_videoEndTimeOut = -1f;
		UIUtils.SetActive(monoData.goScreenDialogue, flag: true);
		_videoCaptionConfigQueue.Clear();
		_currentCaptionConfig = null;
		AudioManager.Instance.PostBGMEvent("stop_BGM_prologue_CG");
		AudioManager.Instance.PostVFXEvent("stop_SFX_prologue_CG");
		StartCoroutine(StartDialogueCo());
	}

	private void OnSkipTimerCallback()
	{
		_skipRemainTime--;
		RefreshSkipBtn();
	}

	private void RefreshSkipBtn()
	{
		if (!_skipBtnShown)
		{
			UIUtils.SetActive(monoData.goSkipDisabled, flag: false);
			UIUtils.SetActive(monoData.btnSkipAll.gameObject, flag: false);
			return;
		}
		if (_skipRemainTime <= 0)
		{
			UIUtils.SetActive(monoData.goSkipDisabled, flag: false);
			UIUtils.SetActive(monoData.btnSkipAll.gameObject, flag: true);
			return;
		}
		UIUtils.SetActive(monoData.goSkipDisabled, flag: true);
		UIUtils.SetActive(monoData.btnSkipAll.gameObject, flag: false);
		monoData.txtSkipDisabledHint.SetText(33341uL, _skipRemainTime);
	}

	private void UpdateCaption(bool show, int? configContent = null)
	{
		if (show)
		{
			monoData.txtContent.SetTBText(configContent);
		}
		else
		{
			monoData.txtContent.SetText("");
		}
	}

	private IEnumerator StartDialogueCo()
	{
		yield return new WaitForSeconds(0.5f);
		AudioManager.Instance.PostAMBEvent("play_SFX_prologue_broadcast_amb_loop");
		UIUtils.SetActive(monoData.goSkipDisabled, flag: false);
		UIUtils.SetActive(monoData.btnSkipAll.gameObject, flag: false);
		while (_screenDialogueConfigQueue.Count > 0)
		{
			AudioManager.Instance.PostVFXEvent("play_SFX_prologue_broadcast_type_loop");
			_currentDialogueConfig = _screenDialogueConfigQueue.Dequeue();
			_cursorCanvasGroup.alpha = 1f;
			if (VocalDefine.TryGetValue(_currentDialogueConfig.Group, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					EnqueueVocal(value.get_Item(i));
				}
			}
			monoData.txtMain.SetTBText(_currentDialogueConfig.Content);
			monoData.txtMain.StartTyping();
			_bgClicked = false;
			while (_typingCom.IsTyping)
			{
				if (_bgClicked)
				{
					monoData.txtMain.QuickTyping();
					_cursorCanvasGroup.alpha = 0f;
					ShutdownVocal(clear: true);
					break;
				}
				yield return null;
			}
			yield return new WaitUntil(() => !_typingCom.IsTyping);
			AudioManager.Instance.PostVFXEvent("stop_SFX_prologue_broadcast_type_loop");
			_bgClicked = false;
			yield return new WaitUntil(() => _bgClicked);
			ShutdownVocal(clear: true);
		}
		AudioManager.Instance.PostAMBEvent("stop_SFX_prologue_broadcast_amb_loop");
		Close();
	}

	private void EnqueueVocal((int, float) config)
	{
		_pendingVocalQueue.Enqueue(config);
	}

	private void PlayVocal((int, float) config)
	{
		_currentVocalIndex = config.Item1;
		_nextVocalEndTime = Time.time + config.Item2;
		AudioManager.Instance.PostVOXEvent("play_voice_broadcast_prologue_" + _currentVocalIndex.ToString("00"));
	}

	private void ShutdownVocal(bool clear = false)
	{
		if (_currentVocalIndex >= 0)
		{
			AudioManager.Instance.PostVOXEvent("stop_voice_broadcast_prologue_" + _currentVocalIndex.ToString("00"));
			_currentVocalIndex = -1;
			_nextVocalEndTime = 0f;
		}
		if (clear)
		{
			_pendingVocalQueue.Clear();
		}
	}

	private void ShutdownAudios()
	{
		AudioManager.Instance.PostBGMEvent("stop_BGM_prologue_CG");
		AudioManager.Instance.PostVFXEvent("stop_SFX_prologue_CG");
		AudioManager.Instance.PostAMBEvent("stop_SFX_prologue_broadcast_amb_loop");
		AudioManager.Instance.PostVFXEvent("stop_SFX_prologue_broadcast_type_loop");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPrologueVideoWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBgCast.onClick.AddListener(OnBgClick);
		monoData.btnSkipAll.onClick.AddListener(OnSkipClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBgCast.onClick.RemoveListener(OnBgClick);
		monoData.btnSkipAll.onClick.RemoveListener(OnSkipClick);
	}
}
