using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleStoryDialogCtrl : HotBehaviour
{
	public Transform rootContent;

	public RawImage bg;

	public RawImage leftHead;

	public TextMeshProUGUI leftNameText;

	public TextMeshProUGUI StoryText;

	public AudioSource BGMAudio;

	public AudioSource EffectAudio;

	public AudioSource ContentAudio;

	public GameObject Bottom;

	public Text AutoPlayBtn;

	public GameObject AutoEffect;

	private static BattleStoryDialogCtrl _instance;

	private int _curIndex;

	private List<BattleStoryContent> _contents = new List<BattleStoryContent>();

	private CallBackVoid _onStoryFinish;

	private bool _isSkip;

	private string _scriptId;

	private float _noTick = 7f;

	private Vector2 _leftNameTextPostion;

	private Dictionary<string, string> _guideLogId = new Dictionary<string, string>
	{
		{ "11043", "1_3" },
		{ "11044", "1_11" },
		{ "11045", "1_18" },
		{ "11046", "1_22" }
	};

	private Dictionary<string, string> _guideLogName = new Dictionary<string, string>
	{
		{ "11043", "0-1战斗前剧情播放(战斗引导开始)" },
		{ "11044", "0-2战斗前剧情播放" },
		{ "11045", "0-3战斗前剧情播放" },
		{ "11046", "0-4战斗前剧情播放" }
	};

	private long _startTime;

	private BattleStoryContent _curContent;

	private BattleStoryContent _lastContent;

	private bool _tempPauseForCameraFocus;

	private bool _tempPauseForUnitEntry;

	private static bool lastIsSkip;

	private static bool lastAutoPlay;

	private string _autoSpriteName = HotBehaviour.LANG("830");

	private string _manualSpriteName = HotBehaviour.LANG("831");

	private string _curContentStr;

	private List<GameObject> _lastGridsEffect = new List<GameObject>();

	private bool _autoPlay;

	private WMTimer _autoTimer;

	private const float AutoInterval = 1.5f;

	private Dictionary<string, AudioClip> _audioClipDic = new Dictionary<string, AudioClip>();

	private string _currentBGM = string.Empty;

	public static BattleStoryDialogCtrl Show(string scriptId, CallBackVoid onStoryFinish)
	{
		if (_instance == null)
		{
			_instance = LogicUtils.AddChild<BattleStoryDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Story/BattleStoryDialog", -1, string.Empty);
			_instance.RecordLeftNameOriginPos();
		}
		_instance.PrepareShow();
		_instance.Init(scriptId, onStoryFinish);
		_instance.PreDisplayNext();
		return _instance;
	}

	private void RecordLeftNameOriginPos()
	{
		_leftNameTextPostion = leftNameText.transform.localPosition;
	}

	private void PrepareShow()
	{
		MapRhythmCtrl.inst.Interrupte();
		BattleUI.inst.transform.localScale = Vector3.zero;
		gameObject.SetActive(value: true);
	}

	public void DestroySelf()
	{
		leftNameText.transform.localPosition = _leftNameTextPostion;
		HotBehaviour.Destroy(gameObject);
		_instance = null;
	}

	private void Init(string scriptId, CallBackVoid onStoryFinish)
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			StoryText.lineSpacing = -15f;
			StoryText.enableAutoSizing = true;
		}
		_scriptId = scriptId;
		_startTime = RpcClient.inst.ServerTime;
		if (!LocalPlayer.inst.model.new_player_guide_finish && _guideLogId.ContainsKey(_scriptId))
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_scriptId), _guideLogName.get_Item(_scriptId), _startTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		}
		_onStoryFinish = onStoryFinish;
		_contents = GetContentsByScriptId(scriptId);
		if (BattleAutoCtrl.inst.isAutoOnUI)
		{
			_autoPlay = true;
			if ((object)AutoEffect != null)
			{
				AutoEffect.SetActive(value: true);
			}
		}
		ChangeAutoPlayBtnImage(_autoPlay);
		transform.SetAsLastSibling();
	}

	public List<BattleStoryContent> GetContentsByScriptId(string scriptId)
	{
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(scriptId, LogicCache.DicBattleStoryContentConfig);
		List<BattleStoryContent> list = new List<BattleStoryContent>();
		for (int i = 0; i < listByKey.Count; i++)
		{
			BattleStoryContent item = new BattleStoryContent(listByKey.get_Item(i));
			list.Add(item);
		}
		list.Sort((BattleStoryContent a, BattleStoryContent b) => (a.sortId > b.sortId) ? 1 : ((a.sortId < b.sortId) ? (-1) : 0));
		return list;
	}

	private void PreDisplayNext()
	{
		if (_lastContent != null && !_lastContent.focusPos.IsInvalid)
		{
			if (!_tempPauseForCameraFocus)
			{
				GameCamera.inst.LookAtSmooth(MapGridLayout.inst.ToWorldPos(_curContent.focusPos), null, forceFocus: true);
				_tempPauseForCameraFocus = true;
			}
			else
			{
				GameCamera.inst.SmoothBackToLast();
				_tempPauseForCameraFocus = false;
				DisplayNext();
			}
		}
		else
		{
			DisplayNext();
		}
	}

	private void DisplayNext()
	{
		if (_curIndex >= _contents.Count)
		{
			Close();
			return;
		}
		_curContent = _contents.get_Item(_curIndex);
		_lastContent = _curContent;
		bool flag = _curContent.triggerBornPointPos.Count > 0;
		if (_curContent != null && flag)
		{
			if (!_tempPauseForUnitEntry)
			{
				if (flag)
				{
					BattleVideoManager.Inst.Recorder.RecordStoryEvent(_curContent.triggerBornPointPos);
					OnlyGridVectorParam onlyGridVectorParam = new OnlyGridVectorParam();
					onlyGridVectorParam.pos = _curContent.triggerBornPointPos;
					BattleEventSystem.Inst.DispatchEvent(74, onlyGridVectorParam);
					if (!_curContent.focusPosWhenTalking.IsInvalid)
					{
						GameCamera.inst.LookAtSmooth(_curContent.focusPosWhenTalking, null, forceFocus: true);
					}
					GameCamera.inst.MoveFar();
				}
				_tempPauseForUnitEntry = true;
				rootContent.transform.localScale = Vector3.zero;
				WMTimer.Delay(2f, () =>
				{
					DisplayNext();
				});
			}
			else
			{
				_tempPauseForUnitEntry = false;
				DisplayOne(_curIndex);
			}
		}
		else
		{
			DisplayOne(_curIndex);
		}
	}

	private void DisplayOne(int index)
	{
		rootContent.transform.localScale = Vector3.one;
		if (string.IsNullOrEmpty(_curContent.bgImage))
		{
			bg.gameObject.SetActive(value: false);
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(bg, "Textures/StoryDialog/BG/" + _curContent.bgImage + ".jpg");
		}
		DisplayRoleHeadAndName(_curContent);
		ShowContent(_curContent);
		if (!_curContent.focusPosWhenTalking.IsInvalid)
		{
			GameCamera.inst.LookAtSmooth(_curContent.focusPosWhenTalking, null, forceFocus: true);
		}
		_curIndex++;
	}

	public static bool GetLastIsSkip()
	{
		return lastIsSkip;
	}

	public static bool GetLastAutoPlay()
	{
		return lastAutoPlay;
	}

	private void Close()
	{
		if (_curIndex <= _contents.Count)
		{
			TriggerRemainEvent();
		}
		if (!LocalPlayer.inst.model.new_player_guide_finish && _guideLogId.ContainsKey(_scriptId))
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_scriptId), _guideLogName.get_Item(_scriptId), _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide, needSkipAndAuto: true, _isSkip, _autoPlay);
		}
		lastIsSkip = _isSkip;
		lastAutoPlay = _autoPlay;
		_isSkip = false;
		_curIndex = 0;
		if (_onStoryFinish != null)
		{
			_onStoryFinish();
		}
		_contents.Clear();
		_lastContent = null;
		gameObject.SetActive(value: false);
		BattleUI.inst.transform.localScale = Vector3.one;
		MapRhythmCtrl.inst.Recovery();
		ClearGridMark();
		_tempPauseForCameraFocus = false;
		WMTimer.Cancel(_autoTimer);
	}

	private void TriggerRemainEvent()
	{
		_curIndex--;
		for (_curIndex = Mathf.Max(0, _curIndex); _curIndex < _contents.Count; _curIndex++)
		{
			BattleStoryContent battleStoryContent = _contents.get_Item(_curIndex);
			if (battleStoryContent.triggerBornPointPos.Count > 0)
			{
				BattleVideoManager.Inst.Recorder.RecordStoryEvent(battleStoryContent.triggerBornPointPos);
				OnlyGridVectorParam onlyGridVectorParam = new OnlyGridVectorParam();
				onlyGridVectorParam.pos = battleStoryContent.triggerBornPointPos;
				BattleEventSystem.Inst.DispatchEvent(74, onlyGridVectorParam);
			}
		}
	}

	public void OnClickNext()
	{
		if (!_autoPlay && !_tempPauseForUnitEntry)
		{
			PreDisplayNext();
		}
	}

	public void OnClickSkip()
	{
		_isSkip = true;
		Close();
	}

	public void OnClickAuto()
	{
		_autoPlay = !_autoPlay;
		if ((object)AutoEffect != null)
		{
			AutoEffect.SetActive(_autoPlay);
		}
		ChangeAutoPlayBtnImage(_autoPlay);
		if (_autoPlay)
		{
			OnAutoPlay();
		}
		if (!_autoPlay)
		{
			WMTimer.Cancel(_autoTimer);
		}
	}

	private void ChangeAutoPlayBtnImage(bool auto)
	{
		AutoPlayBtn.text = ((!auto) ? _autoSpriteName : _manualSpriteName);
	}

	private void ShowContent(BattleStoryContent content)
	{
		if (!string.IsNullOrEmpty(content.contentAudio))
		{
			PlayContentAudio(content.contentAudio);
		}
		ShowText(content);
		ShowImportantGrids(content);
	}

	private void ShowText(BattleStoryContent content)
	{
		string content2 = content.content;
		content2 = WMUtils.ProcessSuperscript(content2);
		content2 = content2.Replace("#self", LocalPlayer.inst.model.nickname);
		_curContentStr = content2;
		Bottom.SetActive(_curContentStr != string.Empty);
		StoryText.text = "<line-height=100%><voffset=1em>" + _curContentStr;
		OnAutoPlay();
	}

	private void ShowImportantGrids(BattleStoryContent content)
	{
		ClearGridMark();
		if (!string.IsNullOrEmpty(content.gridEffect))
		{
			for (int i = 0; i < content.importantGrids.Count; i++)
			{
				_lastGridsEffect.Add(ShowGridMark(content.gridEffect, content.importantGrids.get_Item(i)));
			}
		}
	}

	private GameObject ShowGridMark(string effectName, GridVector pos)
	{
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("Effect/BattleFieldEffect/" + effectName));
		gameObject.transform.SetParent(MapCtrl.inst.MarkGridsAnchor);
		gameObject.transform.position = MapCtrl.ToWorldPosWithHeight(pos, offsetForZFight: true);
		return gameObject;
	}

	private void ClearGridMark()
	{
		while (_lastGridsEffect.Count > 0)
		{
			HotBehaviour.Destroy(_lastGridsEffect.get_Item(0));
			_lastGridsEffect.RemoveAt(0);
		}
	}

	private void OnAutoPlay()
	{
		if (!_autoPlay)
		{
			return;
		}
		_autoTimer = WMTimer.Delay(1.5f, () =>
		{
			if (!ContentAudio.isPlaying)
			{
				PreDisplayNext();
			}
			else
			{
				StartCoroutine(WaitContentAudioFinish());
			}
		});
	}

	private IEnumerator WaitContentAudioFinish()
	{
		while (ContentAudio.isPlaying)
		{
			yield return new WaitForEndOfFrame();
		}
		PreDisplayNext();
	}

	private void DisplayRoleHeadAndName(BattleStoryContent content)
	{
		string text = LogicUtils.SexSelect(content.head);
		WMResourcesHelper.LoadTextureToRawImage(leftHead, "CardFace/zqbd-tx-fg/zqbd-tx-fg_" + text);
		leftNameText.text = "<line-height=100%>" + content.name;
		if (content.name.Contains("<sup>"))
		{
			leftNameText.transform.localPosition = _leftNameTextPostion;
		}
		else
		{
			leftNameText.transform.localPosition = _leftNameTextPostion + new Vector2(0f, _noTick);
		}
	}

	private void PlayBGM(string name)
	{
		if (!(_currentBGM == name))
		{
			_currentBGM = name;
			BGMAudio.Stop();
			if (!_audioClipDic.ContainsKey(name))
			{
				AudioClip value = WMResources.Load<AudioClip>("Sounds/StoryDialog/" + name);
				_audioClipDic.Add(name, value);
			}
			BGMAudio.clip = _audioClipDic.get_Item(name);
			BGMAudio.Play();
		}
	}

	private void PlayEffectAudio(string name)
	{
		EffectAudio.Stop();
		if (!_audioClipDic.ContainsKey(name))
		{
			AudioClip value = WMResources.Load<AudioClip>("Sounds/StoryDialog/" + name);
			_audioClipDic.Add(name, value);
		}
		EffectAudio.clip = _audioClipDic.get_Item(name);
		EffectAudio.Play();
	}

	private void PlayContentAudio(string name)
	{
		ContentAudio.Stop();
		if (!_audioClipDic.ContainsKey(name))
		{
			AudioClip value = WMResources.Load<AudioClip>("Sounds/StoryDialog/" + name);
			_audioClipDic.Add(name, value);
		}
		ContentAudio.clip = _audioClipDic.get_Item(name);
		ContentAudio.Play();
	}
}
