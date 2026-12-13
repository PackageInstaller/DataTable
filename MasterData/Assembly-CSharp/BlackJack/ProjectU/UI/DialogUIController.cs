using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogUIController : UIControllerBase
{
	private DialogCharUIController m_leftCharUIController;

	private DialogCharUIController m_centerCharUIController;

	private DialogCharUIController m_rightCharUIController;

	private DialogBoxUIController m_dialogBoxUIController;

	private List<int> m_ignoreOptions;

	private ConfigDataDialogueInfo m_curDialogInfo;

	private ConfigDataDialogueInfo m_preDialogInfo;

	private Dictionary<string, UnityEngine.Object> m_dynamicRes = new Dictionary<string, UnityEngine.Object>();

	private bool m_currentDialogueIsEnd;

	private bool m_isOpened;

	private int m_currentPlayDialogueId;

	private int m_endDialogTimerCallBackId;

	private bool m_textPlayFinish = true;

	private bool m_soundPlayFinish = true;

	private int m_extraVoiceFinish;

	private bool m_textFrameAnimationPlayFinish = true;

	private GameObject m_effectObject;

	private int m_dialogEffectId = -1;

	[AutoBind("./TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_titleUIState;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./DialogBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_backGroundUIState;

	[AutoBind("./DialogBGGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_backGroundImage;

	[AutoBind("./BGGroundButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_continueButton;

	[AutoBind("./Char/DialogChar0", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_leftChar;

	[AutoBind("./Char/DialogCharCenter", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_centerChar;

	[AutoBind("./Char/DialogChar1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rightChar;

	[AutoBind("./DialogBoxUI", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_dialogBoxUI;

	[AutoBind("./OptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_optionGroup;

	[AutoBind("./OptionGroup/Prefabs/OptionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_optionItemPrefab;

	[AutoBind("./OptionGroup/OptionContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_optionContent;

	[AutoBind("./RightTopButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_topButtonUIState;

	[AutoBind("./RecordButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_recordButton;

	[AutoBind("./RightTopButtonGroup/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_autoPlayButton;

	[AutoBind("./RightTopButtonGroup/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_autoButtonUIState;

	[AutoBind("./RightTopButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skipButton;

	[AutoBind("./EffectNodeRoot1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_effectNodeRoot1;

	[AutoBind("./EffectNodeRoot2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_effectNodeRoot2;

	[AutoBind("./EffectNodeRoot3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_effectNodeRoot3;

	[AutoBind("./DebugRoot/Button", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_debugButton;

	[AutoBind("./DebugRoot/Main", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_debugMain;

	[AutoBind("./DebugRoot/Main/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_debugText;

	private bool IsAutoPlayDialog
	{
		get
		{
			return DialogUITask.IsAutoPlayDialog;
		}
		set
		{
			DialogUITask.IsAutoPlayDialog = value;
		}
	}

	public bool IsEnabledBackgroundMusic { get; set; }

	public event Action<int, int> EventOnChoose;

	public event Action EventOnContinue;

	public event Action EventOnSkip;

	public event Action EventOnDialogRecord;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftCharUIController = GameObjectUtility.AddControllerToGameObject<DialogCharUIController>(m_leftChar);
		m_centerCharUIController = GameObjectUtility.AddControllerToGameObject<DialogCharUIController>(m_centerChar);
		m_rightCharUIController = GameObjectUtility.AddControllerToGameObject<DialogCharUIController>(m_rightChar);
		m_dialogBoxUIController = GameObjectUtility.AddControllerToGameObject<DialogBoxUIController>(m_dialogBoxUI);
		SetButtonClickListener("m_continueButton", OnContinueButtonClickCallBack);
		SetButtonClickListener("m_skipButton", OnSkipButtonClickCallBack);
		SetButtonClickListener("m_recordButton", OnRecordButtonClickCallBack);
		SetButtonClickListener("m_autoPlayButton", OnAutoPlayButtonClickCallBack);
		m_autoButtonUIState.SetToUIStateExtra(IsAutoPlayDialog ? "On" : "Off");
		m_debugMain.SetActiveSafely(_1: false);
		m_debugButton.SetActiveSafely(_1: false);
	}

	public void Clean()
	{
		ClearDialogShowContext();
		m_curDialogInfo = null;
		m_leftCharUIController.SetToUIStateExtra(false, true, true);
		m_centerCharUIController.SetToUIStateExtra(false, true, true);
		m_rightCharUIController.SetToUIStateExtra(false, true, true);
		m_leftCharUIController.ClearFlatActorWrap();
		m_centerCharUIController.ClearFlatActorWrap();
		m_rightCharUIController.ClearFlatActorWrap();
		m_dialogBoxUIController.Clean();
		m_optionGroup.SetActiveSafely(_1: false);
		m_currentDialogueIsEnd = true;
		if (m_effectObject != null)
		{
			m_dialogEffectId = -1;
			UnityEngine.Object.DestroyImmediate(m_effectObject);
			m_effectObject = null;
		}
		Attempt2RemoveDialogEffect();
		IsEnabledBackgroundMusic = false;
	}

	public void ClearWrap()
	{
	}

	public UIProcess CreateShowUIProcess()
	{
		ConfigDataBackgroundInfo configDataBackgroundInfo = ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_curDialogInfo.Background);
		m_backGroundUIState.SetActiveSafely(configDataBackgroundInfo != null);
		m_titleUIState.SetActiveSafely(configDataBackgroundInfo != null);
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		if (configDataBackgroundInfo != null)
		{
			list.Add(string.IsNullOrEmpty(configDataBackgroundInfo.PlaceName) ? new UIPlayingEffectInfo(m_titleUIState, "Close", _1: true) : new UIPlayingEffectInfo(m_titleUIState, "Show"));
			list.Add(new UIPlayingEffectInfo(m_backGroundUIState, "Show"));
		}
		list.Add(GetDialogEffectUIProcess(_1: true));
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list.ToArray());
	}

	public UIProcess CreateSpineUIProcess()
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[3];
		GetCharImageUIEffectInfo((m_preDialogInfo != null) ? m_preDialogInfo.LeftCharImageId : 0, (m_curDialogInfo != null) ? m_curDialogInfo.LeftCharImageId : 0, m_leftCharUIController, out array[0]);
		GetCharImageUIEffectInfo((m_preDialogInfo != null) ? m_preDialogInfo.CenterCharImageId : 0, (m_curDialogInfo != null) ? m_curDialogInfo.CenterCharImageId : 0, m_centerCharUIController, out array[1]);
		GetCharImageUIEffectInfo((m_preDialogInfo != null) ? m_preDialogInfo.RightCharImageId : 0, (m_curDialogInfo != null) ? m_curDialogInfo.RightCharImageId : 0, m_rightCharUIController, out array[2]);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess CreateDialogBoxUIProcess()
	{
		UIPlayingEffectInfo dialogBoxUIProcess = m_dialogBoxUIController.GetDialogBoxUIProcess(_1: true, (m_curDialogInfo != null) ? m_curDialogInfo.FrameType : FrameType.FrameType_Empty, m_curDialogInfo != null && m_curDialogInfo.WordFrameShake);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, dialogBoxUIProcess);
	}

	public void RefreshAutoBtnUI()
	{
		if (m_autoPlayButton.IsActive())
		{
			m_autoButtonUIState.SetToUIStateExtra(IsAutoPlayDialog ? "On" : "Off");
		}
	}

	public List<UIPlayingEffectInfo> UpdateDialogueInfo(ConfigDataDialogueInfo _1, DialogCallType _1, List<int> _1, Dictionary<string, UnityEngine.Object> _1)
	{
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
		m_isOpened = false;
		m_currentPlayDialogueId = 0;
		List<UIPlayingEffectInfo> result = new List<UIPlayingEffectInfo>();
		m_dynamicRes = _1;
		if (_1 != null)
		{
			m_currentPlayDialogueId = _1.ID;
			ProcessDialogAudio(_1.BeginAudio);
			InjectionAndRaiseProcess(_1.BeginEvents);
			UpdateBackgroundImage(_1);
			UpdateCharImageInfo(_1);
			m_dialogBoxUIController.UpdateInfo(_1);
			UpdatePanelComp(_1, _1);
			m_currentDialogueIsEnd = false;
			m_currentPlayDialogueId = _1.ID;
		}
		m_ignoreOptions = _1;
		m_preDialogInfo = m_curDialogInfo;
		m_curDialogInfo = _1;
		return result;
	}

	public void PlayDialogueText(int _1)
	{
		if (m_curDialogInfo == null)
		{
			Debug.LogError("[Dialog] 当前Dialog播放时，对象已被销毁，id = " + _1);
			return;
		}
		Debug.Log($"[Dialog] DialogUIController.PlayDialogueText, m_curDialogInfo: {m_curDialogInfo.ID}, dialogId: {_1}, m_dialogBoxUIController == null: {m_dialogBoxUIController == null}");
		if (_1 == m_curDialogInfo.ID && !(m_dialogBoxUIController == null))
		{
			m_textPlayFinish = false;
			m_dialogBoxUIController.Play(TextPlayFinishCallBack);
			PlayNPCSpeechSound(m_curDialogInfo.ID, m_curDialogInfo.Voice);
			SpineTalkMorphAnimation(IsNeedMouthAnimation(), 100);
			StartSceneActorTalkMorphAnimation(m_curDialogInfo.SceneActorId);
			PlayExtraVoiceSound(m_curDialogInfo);
			StartSceneActorMorphAnimationQueue();
			m_isOpened = true;
		}
	}

	public DialogRecordInfo GetDialogRecordInfo()
	{
		DialogRecordInfo dialogRecordInfo = new DialogRecordInfo();
		if (m_dialogBoxUIController != null)
		{
			dialogRecordInfo.Name = m_dialogBoxUIController.CurrentName;
			dialogRecordInfo.Content = m_dialogBoxUIController.CurrentContent;
		}
		return dialogRecordInfo;
	}

	public UIProcess GetDialogueEndProcess(bool _1 = false)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		m_topButtonUIState.SetActiveSafely(_1: false);
		list.Add(m_leftCharUIController.GetCharUIPlayingInfo(_1: false, _1));
		list.Add(m_centerCharUIController.GetCharUIPlayingInfo(_1: false, _1));
		list.Add(m_rightCharUIController.GetCharUIPlayingInfo(_1: false, _1));
		list.Add(m_dialogBoxUIController.GetDialogBoxUIProcess(_1: false, m_curDialogInfo.FrameType, _1));
		if (m_curDialogInfo != null && ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_curDialogInfo.Background) != null)
		{
			list.Add(new UIPlayingEffectInfo(m_titleUIState, "Close", _1));
			list.Add(new UIPlayingEffectInfo(m_backGroundUIState, "Close", _1));
		}
		list.Add(GetDialogEffectUIProcess(_1: false));
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list.ToArray());
	}

	public UIProcess GetDialogueTextFadeOutProcess()
	{
		UIPlayingEffectInfo dialogBoxUIProcess = m_dialogBoxUIController.GetDialogBoxUIProcess(_1: false, m_curDialogInfo.FrameType);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, dialogBoxUIProcess);
	}

	public void ManualSkipCurDialog()
	{
		if (IsCanSkipCurDialog())
		{
			OnHandleSkipCurDialog();
		}
		else if (IsNeedShowChoiceFrame(m_curDialogInfo))
		{
			OnContinueButtonClickCallBack(null);
		}
	}

	public void OnHandleSkipCurDialog()
	{
		if (IsEnabledBackgroundMusic)
		{
			IsEnabledBackgroundMusic = false;
			AudioPlayUtility.ExitCurrentDialogAndPlayLastMusic();
		}
		AudioPlayUtility.PlayBackGroundMusic("BGM_SkipStory", false, false);
		ProcessDialogEndEvent();
		ClearDialogShowContext();
		if (EventOnSkip != null)
		{
			m_currentDialogueIsEnd = true;
			EventOnSkip();
		}
	}

	public void TextFrameAnimationPlayFinishCallBack(int _1)
	{
		if (!m_textFrameAnimationPlayFinish && m_curDialogInfo != null && m_curDialogInfo.ID == _1)
		{
			m_textFrameAnimationPlayFinish = true;
			DialogPlayFinishCallBack();
		}
	}

	private void UpdateBackgroundImage(ConfigDataDialogueInfo _1)
	{
		ConfigDataBackgroundInfo configDataBackgroundInfo = ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(_1.Background);
		if (configDataBackgroundInfo != null)
		{
			m_titleText.text = ConfigDataUtils._0024kGb(configDataBackgroundInfo.PlaceNameStrKey);
			if (!string.IsNullOrEmpty(configDataBackgroundInfo.MatResPath))
			{
				m_backGroundImage.sprite = null;
				if (m_dynamicRes.ContainsKey(configDataBackgroundInfo.MatResPath))
				{
					m_backGroundImage.material = m_dynamicRes.get_Item(configDataBackgroundInfo.MatResPath) as Material;
					if (_1.BackgroundBlur)
					{
						if (m_backGroundImage.material != null)
						{
							m_backGroundImage.material.SetFloat("_EffectsBlur", 3f);
						}
					}
					else if (m_backGroundImage.material != null)
					{
						m_backGroundImage.material.SetFloat("_EffectsBlur", 0f);
					}
				}
				else
				{
					m_backGroundImage.material = null;
				}
			}
			else
			{
				m_backGroundImage.material = null;
				if (m_dynamicRes.ContainsKey(configDataBackgroundInfo.ResPath))
				{
					m_backGroundImage.sprite = m_dynamicRes.get_Item(configDataBackgroundInfo.ResPath) as Sprite;
				}
				else
				{
					m_backGroundImage.sprite = null;
				}
			}
			AudioPlayUtility.EnterBackgroundDialogAndMuteEnvSound();
		}
		else
		{
			AudioPlayUtility.ExitBackgroundDialogAndUnmuteEnvSound();
		}
	}

	private void UpdateCharImageInfo(ConfigDataDialogueInfo _1)
	{
		m_leftCharUIController.UpdateCharImageType(_1.SpineType);
		m_leftCharUIController.UpdateCharImage(_1.LeftCharImageId, _1.SpineType, _1: false);
		bool flag = _1.Position == PositionType.PositionType_Left;
		m_leftCharUIController.UpdateCharImageColor(flag);
		m_leftCharUIController.UpdateCharEmotion(flag, _1.MotionName, _1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.LeftCharImageId != _1.LeftCharImageId)
		{
			m_leftCharUIController.SetToUIStateExtra(false, true);
		}
		m_centerCharUIController.UpdateCharImageType(1);
		m_centerCharUIController.UpdateCharImage(_1.CenterCharImageId, 1, _1.BackgroundBlur);
		bool flag2 = _1.Position == PositionType.PositionType_Center;
		m_centerCharUIController.UpdateCharImageColor(flag2);
		m_centerCharUIController.UpdateCharEmotion(flag2, _1.MotionName, _1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.CenterCharImageId != _1.CenterCharImageId)
		{
			m_centerCharUIController.SetToUIStateExtra(false, true);
		}
		m_rightCharUIController.UpdateCharImageType(_1.SpineType);
		m_rightCharUIController.UpdateCharImage(_1.RightCharImageId, _1.SpineType, _1: false);
		bool flag3 = _1.Position == PositionType.PositionType_Right;
		m_rightCharUIController.UpdateCharImageColor(flag3);
		m_rightCharUIController.UpdateCharEmotion(flag3, _1.MotionName, _1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.RightCharImageId != _1.RightCharImageId)
		{
			m_rightCharUIController.SetToUIStateExtra(false, true);
		}
		switch (_1.Position)
		{
		case PositionType.PositionType_Left:
			m_leftCharUIController.transform.SetAsLastSibling();
			break;
		case PositionType.PositionType_Center:
			m_centerCharUIController.transform.SetAsLastSibling();
			break;
		case PositionType.PositionType_Right:
			m_rightCharUIController.transform.SetAsLastSibling();
			break;
		}
	}

	private void SpineTalkMorphAnimation(bool _1, int _1)
	{
		if (m_curDialogInfo != null)
		{
			m_leftCharUIController.UpdateCharMonthAnimation(_1 && m_curDialogInfo.Position == PositionType.PositionType_Left, _1, m_soundPlayFinish);
			m_centerCharUIController.UpdateCharMonthAnimation(_1 && m_curDialogInfo.Position == PositionType.PositionType_Center, _1, m_soundPlayFinish);
			m_rightCharUIController.UpdateCharMonthAnimation(_1 && m_curDialogInfo.Position == PositionType.PositionType_Right, _1, m_soundPlayFinish);
		}
	}

	private void StartSceneActorTalkMorphAnimation(int _1)
	{
		StopSceneActorTalkMorphAnimation();
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1) as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.StartTalkMorphAnimation(IsNeedMouthAnimation(), m_soundPlayFinish);
			}
		}
	}

	private void StopSceneActorTalkMorphAnimation()
	{
		if (BattleSceneActorManager.Instance != null && m_curDialogInfo != null && IsNeedMouthAnimation())
		{
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_curDialogInfo.SceneActorId) as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.StopTalkMorphAnimation();
			}
		}
	}

	private void StartSceneActorMorphAnimationQueue()
	{
		if (BattleSceneActorManager.Instance != null && m_curDialogInfo != null)
		{
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_curDialogInfo.SceneActorId) as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.HandleMorphEventQueue();
			}
		}
	}

	private void StopSceneActorMorphAnimationQueue()
	{
		if (BattleSceneActorManager.Instance != null && m_curDialogInfo != null)
		{
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_curDialogInfo.SceneActorId) as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.EndMorphEventQueue();
			}
		}
	}

	private void PlayNPCSpeechSound(int _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		m_soundPlayFinish = false;
		AudioPlayUtility.PlaySpeechSound(_1, () =>
		{
			if (_1 == m_currentPlayDialogueId)
			{
				SoundPlayFinishCallBack();
			}
		});
	}

	private void PlayExtraVoiceSound(ConfigDataDialogueInfo _1)
	{
		if (string.IsNullOrEmpty(_1.ExtraVoice))
		{
			return;
		}
		int dialogId = _1.ID;
		string[] array = _1.ExtraVoice.Split('/');
		m_extraVoiceFinish = array.Length;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			_ = array2[i];
			AudioPlayUtility.PlaySpeechSound(_1.ExtraVoice, () =>
			{
				if (dialogId == m_currentPlayDialogueId)
				{
					ExtraVoicePlayFinishCallBack();
				}
			});
		}
	}

	private void StopNPCSpeechSound()
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
	}

	private void UpdatePanelComp(ConfigDataDialogueInfo _1, DialogCallType _1)
	{
		m_topButtonUIState.SetActiveSafely(_1 == DialogCallType.Normal);
		m_optionGroup.SetActiveSafely(_1: false);
		if (BattleStaticVar.isInCutSceneState)
		{
			if (Singleton<BattleManager>.Instance.curBattle._0024eYC().IsCanSkipSceneAction)
			{
				if (_1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic)
				{
					m_topButtonUIState.SetToUIStateExtra("AutoEmpty", true);
				}
				else
				{
					m_topButtonUIState.SetActiveSafely(_1: false);
				}
			}
			else if (_1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic)
			{
				m_topButtonUIState.SetToUIStateExtra("Auto", true);
			}
			else
			{
				m_topButtonUIState.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_topButtonUIState.SetToUIStateExtra("All", true);
			m_skipButton.SetActiveSafely(_1.PlayMode != DialogPlayMode.DialogPlayMode_Automatic && !_1.ForbidSkip);
			m_autoPlayButton.SetActiveSafely(_1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic);
		}
		m_recordButton.SetActiveSafely(_1 != DialogCallType.Timeline && _1 != DialogCallType.Guide && _1.PlayMode != DialogPlayMode.DialogPlayMode_Automatic);
	}

	private void ClearDialogShowContext()
	{
		m_soundPlayFinish = true;
		m_extraVoiceFinish = 0;
		m_textPlayFinish = true;
		m_textFrameAnimationPlayFinish = true;
		StopSceneActorMorphAnimationQueue();
		SpineTalkMorphAnimation(_1: false, 0);
		StopSceneActorTalkMorphAnimation();
		StopNPCSpeechSound();
	}

	private void GetCharImageUIEffectInfo(int _1, int _1, DialogCharUIController _1, out UIPlayingEffectInfo _1)
	{
		_1 = null;
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1);
		ConfigDataCharacterPicture configDataCharacterPicture2 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1);
		if ((configDataCharacterPicture != null) ^ (configDataCharacterPicture2 != null))
		{
			if (configDataCharacterPicture == null)
			{
				_1 = _1.GetCharUIPlayingInfo(configDataCharacterPicture2.ValidSpine);
			}
			else
			{
				_1 = _1.GetCharUIPlayingInfo(_1: false, !configDataCharacterPicture.ValidSpine);
			}
		}
		else if (configDataCharacterPicture != null)
		{
			if (configDataCharacterPicture.ID != configDataCharacterPicture2.ID)
			{
				if (configDataCharacterPicture.ValidSpine ^ configDataCharacterPicture2.ValidSpine)
				{
					_1 = _1.GetCharUIPlayingInfo(configDataCharacterPicture2.ValidSpine);
				}
				else if (configDataCharacterPicture2.ValidSpine)
				{
					_1 = _1.GetCharUIPlayingInfo(true, false, true);
				}
			}
		}
		else
		{
			_1 = _1.GetCharUIPlayingInfo(false, true);
		}
	}

	private UIPlayingEffectInfo GetDialogEffectUIProcess(bool _1)
	{
		if (_1)
		{
			if (m_curDialogInfo == null || m_curDialogInfo.DialogEffect == 0)
			{
				Attempt2RemoveDialogEffect();
				return null;
			}
			ConfigDataDialogEffect configDataDialogEffect = ConfigDataLoader.Instance.GetConfigDataDialogEffect(m_curDialogInfo.DialogEffect);
			if (configDataDialogEffect == null)
			{
				Attempt2RemoveDialogEffect();
				return null;
			}
			Transform transform;
			if (configDataDialogEffect.LayerIndex == 2)
			{
				transform = m_effectNodeRoot1;
			}
			else
			{
				transform = ((configDataDialogEffect.LayerIndex == 1) ? m_effectNodeRoot2 : m_effectNodeRoot3);
			}
			if (m_curDialogInfo.DialogEffect == m_dialogEffectId)
			{
				if (m_effectObject != null)
				{
					m_effectObject.transform.SetParent(transform, worldPositionStays: true);
				}
				return null;
			}
			Attempt2RemoveDialogEffect();
			m_effectObject = GameObjectInstanteUtil.Instantiate((GameObject)m_dynamicRes.get_Item(configDataDialogEffect.Path), transform);
			m_dialogEffectId = m_curDialogInfo.DialogEffect;
			m_textFrameAnimationPlayFinish = false;
		}
		UIPlayingEffectInfo result = null;
		if (m_effectObject != null)
		{
			CommonUIStateController component = m_effectObject.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				result = new UIPlayingEffectInfo(component, _1 ? "Show" : "Close");
			}
		}
		return result;
	}

	private void Attempt2RemoveDialogEffect()
	{
		if (m_effectObject != null)
		{
			m_dialogEffectId = -1;
			UnityEngine.Object.DestroyImmediate(m_effectObject);
			m_effectObject = null;
		}
	}

	private bool IsNeedMouthAnimation()
	{
		if (m_curDialogInfo == null)
		{
			return false;
		}
		if (m_curDialogInfo.FrameType == FrameType.FrameType_Think || m_curDialogInfo.FrameType == FrameType.FrameType_Aside || m_curDialogInfo.FrameType == FrameType.FrameType_Aside_taiwu || m_curDialogInfo.FrameType == FrameType.FrameType_Think_taiwu || m_curDialogInfo.Position == PositionType.PositionType_vacancy)
		{
			return false;
		}
		return true;
	}

	private void ProcessDialogEndEvent()
	{
		if (m_curDialogInfo != null)
		{
			ProcessDialogAudio(m_curDialogInfo.EndAudio);
			InjectionAndRaiseProcess(m_curDialogInfo.EndEvents);
		}
	}

	private bool IsCanSkipCurDialog()
	{
		if (!m_isOpened)
		{
			return false;
		}
		if (m_currentDialogueIsEnd)
		{
			return false;
		}
		return true;
	}

	private bool IsNeedShowDialogSkipBox()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattleState != null && Singleton<BattleManager>.Instance.curBattleState.battleStateType == EBattleStateType.MainBattleScene)
		{
			return false;
		}
		return true;
	}

	private void TextPlayFinishCallBack()
	{
		if (!m_textPlayFinish)
		{
			m_textPlayFinish = true;
			DialogPlayFinishCallBack();
			if (m_curDialogInfo != null && m_curDialogInfo.ID == m_currentPlayDialogueId && IsNeedShowChoiceFrame(m_curDialogInfo))
			{
				ProcessShowOptions();
			}
		}
	}

	private void SoundPlayFinishCallBack()
	{
		if (!m_soundPlayFinish)
		{
			m_soundPlayFinish = true;
			DialogPlayFinishCallBack();
		}
	}

	private void ExtraVoicePlayFinishCallBack()
	{
		if (m_extraVoiceFinish > 0)
		{
			m_extraVoiceFinish--;
			DialogPlayFinishCallBack();
		}
	}

	private void DialogPlayFinishCallBack()
	{
		if (m_curDialogInfo == null)
		{
			ProcessDialogueFinishEvent();
		}
		else
		{
			if (!m_textPlayFinish || !m_textFrameAnimationPlayFinish)
			{
				return;
			}
			if (m_dialogBoxUIController != null && m_curDialogInfo != null && m_curDialogInfo.PlayMode != DialogPlayMode.DialogPlayMode_Automatic)
			{
				m_dialogBoxUIController.ShowOrHideNextSign(_1: true);
			}
			if (!m_soundPlayFinish || m_extraVoiceFinish != 0)
			{
				return;
			}
			ClearDialogShowContext();
			bool flag = m_curDialogInfo.FrameType == FrameType.FrameType_FullScreenBaomu;
			if ((!flag && m_curDialogInfo.PlayMode != DialogPlayMode.DialogPlayMode_Automatic && (!IsAutoPlayDialog || m_curDialogInfo.PlayMode != DialogPlayMode.DialogPlayMode_Semiautomatic)) || IsNeedShowChoiceFrame(m_curDialogInfo))
			{
				return;
			}
			float num = (float)m_curDialogInfo.AutoPlayDelayTime / 1000f;
			if (!flag && IsAutoPlayDialog && m_curDialogInfo.PlayMode != DialogPlayMode.DialogPlayMode_Automatic && string.IsNullOrEmpty(m_curDialogInfo.Voice))
			{
				num += (float)ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_DialogDelayExtraTime) / 1000f;
			}
			int curDialogId = m_curDialogInfo.ID;
			m_endDialogTimerCallBackId = Singleton<TimerManager>.Instance.Start(num, () =>
			{
				if (m_currentPlayDialogueId == curDialogId)
				{
					ProcessDialogueFinishEvent();
				}
				m_endDialogTimerCallBackId = 0;
			});
		}
	}

	private void ProcessDialogAudio(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		string[] array = _1.Split('/');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrEmpty(text))
			{
				if (text.StartsWith("BGM_"))
				{
					AudioPlayUtility.PlayDialogMusic(text);
					IsEnabledBackgroundMusic = true;
				}
				else
				{
					AudioPlayUtility.PlaySoundIndependently(text);
				}
			}
		}
	}

	private void InjectionAndRaiseProcess([NotNull] List<int> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("eventList");
		}
		if (_1.Count == 0)
		{
			return;
		}
		List<ActionProcess> list = new List<ActionProcess>();
		foreach (int item in _1)
		{
			list.Add(GetProcessFromEvent(item));
		}
		foreach (ActionProcess item2 in list)
		{
			ProcessHandler.HandleProcessImmediately(item2);
		}
	}

	private ActionProcess GetProcessFromEvent(int _1)
	{
		ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionInfo(_1);
		if (configDataBattleSceneActionInfo == null)
		{
			return null;
		}
		ActionProcess actionProcess = null;
		switch (configDataBattleSceneActionInfo.ActionType)
		{
		case BattleSceneActionType.BattleSceneActionType_TimeLine:
		{
			actionProcess = ProcessFactory._0024pZA<ActionProcessTimeLine>(ProcessType.ProcessType_TimeLine);
			int param1OrDefault = configDataBattleSceneActionInfo.GetParam1OrDefault(0);
			int actor = ((param1OrDefault != 0) ? configDataBattleSceneActionInfo.GetParam2OrDefault(0) : 0);
			if (param1OrDefault != 0 && configDataBattleSceneActionInfo.Param3 != null && configDataBattleSceneActionInfo.Param3.Count > 0)
			{
				((ActionProcessTimeLine)actionProcess).m_positionX = configDataBattleSceneActionInfo.Param3.get_Item(0).X;
				((ActionProcessTimeLine)actionProcess).m_positionZ = configDataBattleSceneActionInfo.Param3.get_Item(0).Y;
			}
			((ActionProcessTimeLine)actionProcess).m_positionY = configDataBattleSceneActionInfo.GetParam4OrDefault(0);
			((ActionProcessTimeLine)actionProcess).m_timeLineId = param1OrDefault;
			((ActionProcessTimeLine)actionProcess).m_actor = actor;
			break;
		}
		case BattleSceneActionType.BattleSceneActionType_MorphAnimation:
			actionProcess = ProcessFactory._0024pZA<ActionProcessMorphAnimation>(ProcessType.ProcessType_MorphAnimation);
			((ActionProcessMorphAnimation)actionProcess).m_fadeTime = configDataBattleSceneActionInfo.Param1.get_Item(0);
			((ActionProcessMorphAnimation)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param2.get_Item(0);
			((ActionProcessMorphAnimation)actionProcess).m_res = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_MorphAnimationQueue:
			actionProcess = ProcessFactory._0024pZA<ActionProcessMorphAnimationQueue>(ProcessType.ProcessType_MorphAnimationQueue);
			((ActionProcessMorphAnimationQueue)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param2.get_Item(0);
			((ActionProcessMorphAnimationQueue)actionProcess).m_eventStr = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_ActorAnimation:
			actionProcess = ProcessFactory._0024pZA<ActionProcessActorAnimation>(ProcessType.ProcessType_ActorAnimation);
			((ActionProcessActorAnimation)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param1.get_Item(0);
			((ActionProcessActorAnimation)actionProcess).m_dramaBehaviorId = configDataBattleSceneActionInfo.Param2.get_Item(0);
			((ActionProcessActorAnimation)actionProcess).m_lifeTime = 0;
			if (configDataBattleSceneActionInfo.Param2.get_Item(0) == -1)
			{
				((ActionProcessActorAnimation)actionProcess).m_animationName = configDataBattleSceneActionInfo.Param5;
				((ActionProcessActorAnimation)actionProcess).m_animationDuration = configDataBattleSceneActionInfo.Param6.get_Item(0);
			}
			break;
		case BattleSceneActionType.BattleSceneActionType_ActorAnimationEnd:
			actionProcess = ProcessFactory._0024pZA<ActionProcessActorAnimationEnd>(ProcessType.ProcessType_ActorAnimationEnd);
			((ActionProcessActorAnimationEnd)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param1.get_Item(0);
			break;
		case BattleSceneActionType.BattleSceneActionType_Sound:
			actionProcess = ProcessFactory._0024pZA<ActionProcessPlaySound>(ProcessType.ProcessType_PlaySound);
			((ActionProcessPlaySound)actionProcess).m_resName = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_Music:
			actionProcess = ProcessFactory._0024pZA<ActionProcessPlayMusic>(ProcessType.ProcessType_PlayMusic);
			((ActionProcessPlayMusic)actionProcess).m_bgm = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_CameraShake:
			actionProcess = ProcessFactory._0024pZA<ActionProcessCameraShake>(ProcessType.ProcessType_CameraShake);
			((ActionProcessCameraShake)actionProcess).m_amplitude = configDataBattleSceneActionInfo.GetParam1OrDefault(0);
			((ActionProcessCameraShake)actionProcess).m_frequency = configDataBattleSceneActionInfo.GetParam2OrDefault(0);
			((ActionProcessCameraShake)actionProcess).m_duration = configDataBattleSceneActionInfo.GetParam4OrDefault(0);
			break;
		}
		if (actionProcess != null)
		{
			actionProcess.m_trigerByProcessId = 0;
		}
		return actionProcess;
	}

	private void ProcessDialogueFinishEvent()
	{
		if (!m_currentDialogueIsEnd)
		{
			ProcessDialogEndEvent();
			if (!m_soundPlayFinish || !m_textPlayFinish || !m_textFrameAnimationPlayFinish || m_extraVoiceFinish > 0)
			{
				ClearDialogShowContext();
			}
			if (EventOnContinue != null)
			{
				m_currentDialogueIsEnd = true;
				EventOnContinue();
			}
		}
	}

	private void ProcessShowOptions()
	{
		DialogOptionItemUIController[] componentsInChildren = m_optionContent.GetComponentsInChildren<DialogOptionItemUIController>();
		int num = 0;
		for (int i = 0; i < m_curDialogInfo.ChooseItems.Count; i++)
		{
			if (m_ignoreOptions == null || !m_ignoreOptions.Contains(i))
			{
				ConfigDataDialogChooseItem configDataDialogChooseItem = m_curDialogInfo.ChooseItems.get_Item(i);
				DialogOptionItemUIController dialogOptionItemUIController;
				if (num < componentsInChildren.Length)
				{
					dialogOptionItemUIController = componentsInChildren[num];
				}
				else
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_optionItemPrefab, m_optionContent);
					gameObject.SetActiveSafely(_1: true);
					dialogOptionItemUIController = GameObjectUtility.AddControllerToGameObject<DialogOptionItemUIController>(gameObject);
				}
				dialogOptionItemUIController.UpdateInfo(configDataDialogChooseItem, i, OnOptionButtonClickCallBack);
				num++;
			}
		}
		while (num < componentsInChildren.Length)
		{
			componentsInChildren[num++].ShowOrHideItem(_1: false);
		}
		m_optionGroup.SetActiveSafely(_1: true);
	}

	private bool IsNeedShowChoiceFrame(ConfigDataDialogueInfo _1)
	{
		if (_1 == null || _1.ChooseItems == null)
		{
			return false;
		}
		return _1.ChooseItems.Count > 0;
	}

	private void OnContinueButtonClickCallBack(UIControllerBase _1)
	{
		if (IsCanSkipCurDialog() && m_curDialogInfo.PlayMode != DialogPlayMode.DialogPlayMode_Automatic && !(m_dialogBoxUIController == null))
		{
			if (!m_dialogBoxUIController.IsComplete)
			{
				m_dialogBoxUIController.SetDialogBoxOnFinish();
			}
			else if (IsNeedShowChoiceFrame(m_curDialogInfo))
			{
				ProcessShowOptions();
			}
			else
			{
				ProcessDialogueFinishEvent();
			}
		}
	}

	private void OnSkipButtonClickCallBack(UIControllerBase _1)
	{
		if (IsCanSkipCurDialog())
		{
			if (IsNeedShowChoiceFrame(m_curDialogInfo))
			{
				OnContinueButtonClickCallBack(null);
			}
			else if (!IsNeedShowDialogSkipBox())
			{
				OnHandleSkipCurDialog();
			}
			else
			{
				HandleSkipDialogueWithMsgBox();
			}
		}
	}

	private void HandleSkipDialogueWithMsgBox()
	{
		if (m_autoPlayButton.gameObject.activeSelf && IsAutoPlayDialog)
		{
			SetAutoPlayDialogueInternal(_1: false);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Skip);
			string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_MessageBoxCancel);
			DialogSkipBoxUITask.ShowDialogSkipBox(m_curDialogInfo.SkipMessageID, text, text2, () =>
			{
				OnHandleSkipCurDialog();
				IsAutoPlayDialog = true;
			}, null);
		}
		else
		{
			string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Skip);
			string text4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_MessageBoxCancel);
			DialogSkipBoxUITask.ShowDialogSkipBox(m_curDialogInfo.SkipMessageID, text3, text4, OnHandleSkipCurDialog, null);
		}
	}

	private void SetAutoPlayDialogueInternal(bool _1)
	{
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
		if (_1)
		{
			IsAutoPlayDialog = true;
			m_autoButtonUIState.SetToUIStateExtra("On");
			DialogPlayFinishCallBack();
			return;
		}
		IsAutoPlayDialog = false;
		m_autoButtonUIState.SetToUIStateExtra("Off");
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
	}

	private void OnOptionButtonClickCallBack(int _1, int _1)
	{
		if (!m_currentDialogueIsEnd)
		{
			ProcessDialogEndEvent();
			ClearDialogShowContext();
			if (IsNeedShowChoiceFrame(m_curDialogInfo) && EventOnChoose != null)
			{
				m_currentDialogueIsEnd = true;
				EventOnChoose(_1, _1);
			}
		}
	}

	private void OnRecordButtonClickCallBack(UIControllerBase _1)
	{
		if (m_isOpened)
		{
			if (m_autoPlayButton.gameObject.activeSelf && IsAutoPlayDialog)
			{
				IsAutoPlayDialog = false;
				m_autoButtonUIState.SetToUIStateExtra("Off");
			}
			if (m_endDialogTimerCallBackId != 0)
			{
				Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
				m_endDialogTimerCallBackId = 0;
			}
			if (EventOnDialogRecord != null)
			{
				EventOnDialogRecord();
			}
		}
	}

	private void OnAutoPlayButtonClickCallBack(UIControllerBase _1)
	{
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
		IsAutoPlayDialog = !IsAutoPlayDialog;
		if (IsAutoPlayDialog)
		{
			DialogPlayFinishCallBack();
		}
		m_autoButtonUIState.SetToUIStateExtra(IsAutoPlayDialog ? "On" : "Off");
	}

	private void OnDebugButtonClickCallBack(UIControllerBase _1)
	{
		m_debugMain.SetActiveSafely(!m_debugMain.gameObject.activeSelf);
	}
}
