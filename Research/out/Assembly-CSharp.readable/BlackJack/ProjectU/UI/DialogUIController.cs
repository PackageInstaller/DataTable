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
		m_debugMain.SetActiveSafely(p2: false);
		m_debugButton.SetActiveSafely(p2: false);
	}

	public void Clean()
	{
		ClearDialogShowContext();
		m_curDialogInfo = null;
		m_leftCharUIController.SetToUIStateExtra(p1: false, p2: true, p3: true);
		m_centerCharUIController.SetToUIStateExtra(p1: false, p2: true, p3: true);
		m_rightCharUIController.SetToUIStateExtra(p1: false, p2: true, p3: true);
		m_leftCharUIController.ClearFlatActorWrap();
		m_centerCharUIController.ClearFlatActorWrap();
		m_rightCharUIController.ClearFlatActorWrap();
		m_dialogBoxUIController.Clean();
		m_optionGroup.SetActiveSafely(p2: false);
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

	public void PrepareBackgroundForResume(ConfigDataDialogueInfo p1)
	{
		if (p1 != null && p1.Background == 0)
		{
			m_backGroundUIState.SetActiveSafely(p2: false);
			m_titleUIState.SetActiveSafely(p2: false);
		}
	}

	public UIProcess CreateShowUIProcess()
	{
		ConfigDataBackgroundInfo configDataBackgroundInfo = ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_curDialogInfo.Background);
		m_backGroundUIState.SetActiveSafely(configDataBackgroundInfo != null);
		m_titleUIState.SetActiveSafely(configDataBackgroundInfo != null);
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		if (configDataBackgroundInfo != null)
		{
			list.Add(string.IsNullOrEmpty(configDataBackgroundInfo.PlaceName) ? new UIPlayingEffectInfo(m_titleUIState, "Close", p3: true) : new UIPlayingEffectInfo(m_titleUIState, "Show"));
			list.Add(new UIPlayingEffectInfo(m_backGroundUIState, "Show"));
		}
		list.Add(GetDialogEffectUIProcess(p1: true));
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
		UIPlayingEffectInfo dialogBoxUIProcess = m_dialogBoxUIController.GetDialogBoxUIProcess(p1: true, (m_curDialogInfo != null) ? m_curDialogInfo.FrameType : FrameType.FrameType_Empty, m_curDialogInfo != null && m_curDialogInfo.WordFrameShake);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, dialogBoxUIProcess);
	}

	public void RefreshAutoBtnUI()
	{
		if (m_autoPlayButton.IsActive())
		{
			m_autoButtonUIState.SetToUIStateExtra(IsAutoPlayDialog ? "On" : "Off");
		}
	}

	public List<UIPlayingEffectInfo> UpdateDialogueInfo(ConfigDataDialogueInfo p1, DialogCallType p2, List<int> p3, Dictionary<string, UnityEngine.Object> p4)
	{
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
		m_isOpened = false;
		m_currentPlayDialogueId = 0;
		List<UIPlayingEffectInfo> result = new List<UIPlayingEffectInfo>();
		m_dynamicRes = p4;
		if (p1 != null)
		{
			m_currentPlayDialogueId = p1.ID;
			ProcessDialogAudio(p1.BeginAudio);
			InjectionAndRaiseProcess(p1.BeginEvents);
			UpdateBackgroundImage(p1);
			UpdateCharImageInfo(p1);
			m_dialogBoxUIController.UpdateInfo(p1);
			UpdatePanelComp(p1, p2);
			m_currentDialogueIsEnd = false;
			m_currentPlayDialogueId = p1.ID;
		}
		m_ignoreOptions = p3;
		m_preDialogInfo = m_curDialogInfo;
		m_curDialogInfo = p1;
		return result;
	}

	public void PlayDialogueText(int p1)
	{
		if (m_curDialogInfo == null)
		{
			Debug.LogError("[Dialog] 当前Dialog播放时，对象已被销毁，id = " + p1);
			return;
		}
		Debug.Log($"[Dialog] DialogUIController.PlayDialogueText, m_curDialogInfo: {m_curDialogInfo.ID}, dialogId: {p1}, m_dialogBoxUIController == null: {m_dialogBoxUIController == null}");
		if (p1 == m_curDialogInfo.ID && !(m_dialogBoxUIController == null))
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

	public UIProcess GetDialogueEndProcess(bool p1 = false)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		m_topButtonUIState.SetActiveSafely(p2: false);
		list.Add(m_leftCharUIController.GetCharUIPlayingInfo(p1: false, p1));
		list.Add(m_centerCharUIController.GetCharUIPlayingInfo(p1: false, p1));
		list.Add(m_rightCharUIController.GetCharUIPlayingInfo(p1: false, p1));
		list.Add(m_dialogBoxUIController.GetDialogBoxUIProcess(p1: false, m_curDialogInfo.FrameType, p1));
		if (m_curDialogInfo != null && ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_curDialogInfo.Background) != null)
		{
			list.Add(new UIPlayingEffectInfo(m_titleUIState, "Close", p1));
			list.Add(new UIPlayingEffectInfo(m_backGroundUIState, "Close", p1));
		}
		list.Add(GetDialogEffectUIProcess(p1: false));
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list.ToArray());
	}

	public UIProcess GetDialogueTextFadeOutProcess()
	{
		UIPlayingEffectInfo dialogBoxUIProcess = m_dialogBoxUIController.GetDialogBoxUIProcess(p1: false, m_curDialogInfo.FrameType);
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_SkipStory", p2: false, p3: false);
		ProcessDialogEndEvent();
		ClearDialogShowContext();
		if (EventOnSkip != null)
		{
			m_currentDialogueIsEnd = true;
			EventOnSkip();
		}
	}

	public void TextFrameAnimationPlayFinishCallBack(int p1)
	{
		if (!m_textFrameAnimationPlayFinish && m_curDialogInfo != null && m_curDialogInfo.ID == p1)
		{
			m_textFrameAnimationPlayFinish = true;
			DialogPlayFinishCallBack();
		}
	}

	private void UpdateBackgroundImage(ConfigDataDialogueInfo p1)
	{
		ConfigDataBackgroundInfo configDataBackgroundInfo = ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(p1.Background);
		if (configDataBackgroundInfo != null)
		{
			m_titleText.text = ConfigDataUtils._0024Shb(configDataBackgroundInfo.PlaceNameStrKey);
			if (!string.IsNullOrEmpty(configDataBackgroundInfo.MatResPath))
			{
				m_backGroundImage.sprite = null;
				if (m_dynamicRes.ContainsKey(configDataBackgroundInfo.MatResPath))
				{
					m_backGroundImage.material = m_dynamicRes.get_Item(configDataBackgroundInfo.MatResPath) as Material;
					if (p1.BackgroundBlur)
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

	private void UpdateCharImageInfo(ConfigDataDialogueInfo p1)
	{
		m_leftCharUIController.UpdateCharImageType(p1.SpineType);
		m_leftCharUIController.UpdateCharImage(p1.LeftCharImageId, p1.SpineType, p3: false);
		bool p2 = p1.Position == PositionType.PositionType_Left;
		m_leftCharUIController.UpdateCharImageColor(p2);
		m_leftCharUIController.UpdateCharEmotion(p2, p1.MotionName, p1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.LeftCharImageId != p1.LeftCharImageId)
		{
			m_leftCharUIController.SetToUIStateExtra(p1: false, p2: true);
		}
		m_centerCharUIController.UpdateCharImageType(1);
		m_centerCharUIController.UpdateCharImage(p1.CenterCharImageId, 1, p1.BackgroundBlur);
		bool p3 = p1.Position == PositionType.PositionType_Center;
		m_centerCharUIController.UpdateCharImageColor(p3);
		m_centerCharUIController.UpdateCharEmotion(p3, p1.MotionName, p1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.CenterCharImageId != p1.CenterCharImageId)
		{
			m_centerCharUIController.SetToUIStateExtra(p1: false, p2: true);
		}
		m_rightCharUIController.UpdateCharImageType(p1.SpineType);
		m_rightCharUIController.UpdateCharImage(p1.RightCharImageId, p1.SpineType, p3: false);
		bool p4 = p1.Position == PositionType.PositionType_Right;
		m_rightCharUIController.UpdateCharImageColor(p4);
		m_rightCharUIController.UpdateCharEmotion(p4, p1.MotionName, p1.EmotionName);
		if (m_curDialogInfo != null && m_curDialogInfo.RightCharImageId != p1.RightCharImageId)
		{
			m_rightCharUIController.SetToUIStateExtra(p1: false, p2: true);
		}
		switch (p1.Position)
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

	private void SpineTalkMorphAnimation(bool p1, int p2)
	{
		if (m_curDialogInfo != null)
		{
			m_leftCharUIController.UpdateCharMonthAnimation(p1 && m_curDialogInfo.Position == PositionType.PositionType_Left, p2, m_soundPlayFinish);
			m_centerCharUIController.UpdateCharMonthAnimation(p1 && m_curDialogInfo.Position == PositionType.PositionType_Center, p2, m_soundPlayFinish);
			m_rightCharUIController.UpdateCharMonthAnimation(p1 && m_curDialogInfo.Position == PositionType.PositionType_Right, p2, m_soundPlayFinish);
		}
	}

	private void StartSceneActorTalkMorphAnimation(int p1)
	{
		StopSceneActorTalkMorphAnimation();
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1) as BattleSceneActor;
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

	private void PlayNPCSpeechSound(int p1, string p2)
	{
		if (string.IsNullOrEmpty(p2))
		{
			return;
		}
		m_soundPlayFinish = false;
		AudioPlayUtility.PlaySpeechSound(p2, () =>
		{
			if (p1 == m_currentPlayDialogueId)
			{
				SoundPlayFinishCallBack();
			}
		});
	}

	private void PlayExtraVoiceSound(ConfigDataDialogueInfo p1)
	{
		if (string.IsNullOrEmpty(p1.ExtraVoice))
		{
			return;
		}
		int dialogId = p1.ID;
		string[] array = p1.ExtraVoice.Split('/');
		m_extraVoiceFinish = array.Length;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			_ = array2[i];
			AudioPlayUtility.PlaySpeechSound(p1.ExtraVoice, () =>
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

	private void UpdatePanelComp(ConfigDataDialogueInfo p1, DialogCallType p2)
	{
		m_topButtonUIState.SetActiveSafely(p2 == DialogCallType.Normal);
		m_optionGroup.SetActiveSafely(p2: false);
		if (BattleStaticVar.isInCutSceneState)
		{
			if (Singleton<BattleManager>.Instance.curBattle._0024ied().IsCanSkipSceneAction)
			{
				if (p1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic)
				{
					m_topButtonUIState.SetToUIStateExtra("AutoEmpty", p2: true);
				}
				else
				{
					m_topButtonUIState.SetActiveSafely(p2: false);
				}
			}
			else if (p1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic)
			{
				m_topButtonUIState.SetToUIStateExtra("Auto", p2: true);
			}
			else
			{
				m_topButtonUIState.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_topButtonUIState.SetToUIStateExtra("All", p2: true);
			m_skipButton.SetActiveSafely(p1.PlayMode != DialogPlayMode.DialogPlayMode_Automatic && !p1.ForbidSkip);
			m_autoPlayButton.SetActiveSafely(p1.PlayMode == DialogPlayMode.DialogPlayMode_Semiautomatic);
		}
		m_recordButton.SetActiveSafely(p2 != DialogCallType.Timeline && p2 != DialogCallType.Guide && p1.PlayMode != DialogPlayMode.DialogPlayMode_Automatic);
	}

	private void ClearDialogShowContext()
	{
		m_soundPlayFinish = true;
		m_extraVoiceFinish = 0;
		m_textPlayFinish = true;
		m_textFrameAnimationPlayFinish = true;
		StopSceneActorMorphAnimationQueue();
		SpineTalkMorphAnimation(p1: false, 0);
		StopSceneActorTalkMorphAnimation();
		StopNPCSpeechSound();
	}

	private void GetCharImageUIEffectInfo(int p1, int p2, DialogCharUIController p3, out UIPlayingEffectInfo p4)
	{
		p4 = null;
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p1);
		ConfigDataCharacterPicture configDataCharacterPicture2 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p2);
		if ((configDataCharacterPicture != null) ^ (configDataCharacterPicture2 != null))
		{
			if (configDataCharacterPicture == null)
			{
				p4 = p3.GetCharUIPlayingInfo(configDataCharacterPicture2.ValidSpine);
			}
			else
			{
				p4 = p3.GetCharUIPlayingInfo(p1: false, !configDataCharacterPicture.ValidSpine);
			}
		}
		else if (configDataCharacterPicture != null)
		{
			if (configDataCharacterPicture.ID != configDataCharacterPicture2.ID)
			{
				if (configDataCharacterPicture.ValidSpine ^ configDataCharacterPicture2.ValidSpine)
				{
					p4 = p3.GetCharUIPlayingInfo(configDataCharacterPicture2.ValidSpine);
				}
				else if (configDataCharacterPicture2.ValidSpine)
				{
					p4 = p3.GetCharUIPlayingInfo(p1: true, p2: false, p3: true);
				}
			}
		}
		else
		{
			p4 = p3.GetCharUIPlayingInfo(p1: false, p2: true);
		}
	}

	private UIPlayingEffectInfo GetDialogEffectUIProcess(bool p1)
	{
		if (p1)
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
				result = new UIPlayingEffectInfo(component, p1 ? "Show" : "Close");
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
				m_dialogBoxUIController.ShowOrHideNextSign(p1: true);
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
				num += (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DialogDelayExtraTime) / 1000f;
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

	private void ProcessDialogAudio(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		string[] array = p1.Split('/');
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

	private void InjectionAndRaiseProcess([NotNull] List<int> p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("eventList");
		}
		if (p1.Count == 0)
		{
			return;
		}
		List<ActionProcess> list = new List<ActionProcess>();
		foreach (int item in p1)
		{
			list.Add(GetProcessFromEvent(item));
		}
		foreach (ActionProcess item2 in list)
		{
			ProcessHandler.HandleProcessImmediately(item2);
		}
	}

	private ActionProcess GetProcessFromEvent(int p1)
	{
		ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionInfo(p1);
		if (configDataBattleSceneActionInfo == null)
		{
			return null;
		}
		ActionProcess actionProcess = null;
		switch (configDataBattleSceneActionInfo.ActionType)
		{
		case BattleSceneActionType.BattleSceneActionType_TimeLine:
		{
			actionProcess = ProcessFactory._0024vab<ActionProcessTimeLine>(ProcessType.ProcessType_TimeLine);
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
			actionProcess = ProcessFactory._0024vab<ActionProcessMorphAnimation>(ProcessType.ProcessType_MorphAnimation);
			((ActionProcessMorphAnimation)actionProcess).m_fadeTime = configDataBattleSceneActionInfo.Param1.get_Item(0);
			((ActionProcessMorphAnimation)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param2.get_Item(0);
			((ActionProcessMorphAnimation)actionProcess).m_res = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_MorphAnimationQueue:
			actionProcess = ProcessFactory._0024vab<ActionProcessMorphAnimationQueue>(ProcessType.ProcessType_MorphAnimationQueue);
			((ActionProcessMorphAnimationQueue)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param2.get_Item(0);
			((ActionProcessMorphAnimationQueue)actionProcess).m_eventStr = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_ActorAnimation:
			actionProcess = ProcessFactory._0024vab<ActionProcessActorAnimation>(ProcessType.ProcessType_ActorAnimation);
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
			actionProcess = ProcessFactory._0024vab<ActionProcessActorAnimationEnd>(ProcessType.ProcessType_ActorAnimationEnd);
			((ActionProcessActorAnimationEnd)actionProcess).m_actorId = configDataBattleSceneActionInfo.Param1.get_Item(0);
			break;
		case BattleSceneActionType.BattleSceneActionType_Sound:
			actionProcess = ProcessFactory._0024vab<ActionProcessPlaySound>(ProcessType.ProcessType_PlaySound);
			((ActionProcessPlaySound)actionProcess).m_resName = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_Music:
			actionProcess = ProcessFactory._0024vab<ActionProcessPlayMusic>(ProcessType.ProcessType_PlayMusic);
			((ActionProcessPlayMusic)actionProcess).m_bgm = configDataBattleSceneActionInfo.Param5;
			break;
		case BattleSceneActionType.BattleSceneActionType_CameraShake:
			actionProcess = ProcessFactory._0024vab<ActionProcessCameraShake>(ProcessType.ProcessType_CameraShake);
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
				ConfigDataDialogChooseItem p = m_curDialogInfo.ChooseItems.get_Item(i);
				DialogOptionItemUIController dialogOptionItemUIController;
				if (num < componentsInChildren.Length)
				{
					dialogOptionItemUIController = componentsInChildren[num];
				}
				else
				{
					GameObject p2 = GameObjectInstanteUtil.Instantiate(m_optionItemPrefab, m_optionContent);
					p2.SetActiveSafely(p2: true);
					dialogOptionItemUIController = GameObjectUtility.AddControllerToGameObject<DialogOptionItemUIController>(p2);
				}
				dialogOptionItemUIController.UpdateInfo(p, i, OnOptionButtonClickCallBack);
				num++;
			}
		}
		while (num < componentsInChildren.Length)
		{
			componentsInChildren[num++].ShowOrHideItem(p1: false);
		}
		m_optionGroup.SetActiveSafely(p2: true);
	}

	private bool IsNeedShowChoiceFrame(ConfigDataDialogueInfo p1)
	{
		if (p1 == null || p1.ChooseItems == null)
		{
			return false;
		}
		return p1.ChooseItems.Count > 0;
	}

	private void OnContinueButtonClickCallBack(UIControllerBase p1)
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

	private void OnSkipButtonClickCallBack(UIControllerBase p1)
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
			SetAutoPlayDialogueInternal(p1: false);
			string p = ConfigDataUtils._0024thb(StringTableId.StringTableId_Skip);
			string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel);
			DialogSkipBoxUITask.ShowDialogSkipBox(m_curDialogInfo.SkipMessageID, p, p2, () =>
			{
				OnHandleSkipCurDialog();
				IsAutoPlayDialog = true;
			}, null);
		}
		else
		{
			string p3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Skip);
			string p4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel);
			DialogSkipBoxUITask.ShowDialogSkipBox(m_curDialogInfo.SkipMessageID, p3, p4, OnHandleSkipCurDialog, null);
		}
	}

	private void SetAutoPlayDialogueInternal(bool p1)
	{
		if (m_endDialogTimerCallBackId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_endDialogTimerCallBackId);
			m_endDialogTimerCallBackId = 0;
		}
		if (p1)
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

	private void OnOptionButtonClickCallBack(int p1, int p2)
	{
		if (!m_currentDialogueIsEnd)
		{
			ProcessDialogEndEvent();
			ClearDialogShowContext();
			if (IsNeedShowChoiceFrame(m_curDialogInfo) && EventOnChoose != null)
			{
				m_currentDialogueIsEnd = true;
				EventOnChoose(p1, p2);
			}
		}
	}

	private void OnRecordButtonClickCallBack(UIControllerBase p1)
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

	private void OnAutoPlayButtonClickCallBack(UIControllerBase p1)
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

	private void OnDebugButtonClickCallBack(UIControllerBase p1)
	{
		m_debugMain.SetActiveSafely(!m_debugMain.gameObject.activeSelf);
	}
}
