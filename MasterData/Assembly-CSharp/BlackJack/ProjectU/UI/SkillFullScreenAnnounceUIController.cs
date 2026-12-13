using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillFullScreenAnnounceUIController : UIControllerBase
{
	private Action m_onEnd;

	private int m_timerId;

	private ReinforceFullScreenAnnounceUICtrl m_reinforceScreenUICtrl;

	[AutoBind("./BigTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bigSkillState;

	[AutoBind("./BigTip/InfoRoot/Mask/EyesImg", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_characterEyeImage;

	[AutoBind("./BigTip/InfoRoot/CoverImages/LineUp/SkillName/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillBigName;

	[AutoBind("./SmallTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_smallSkillState;

	[AutoBind("./SmallTip/MainRoot/SkillIconGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillIcon;

	[AutoBind("./SmallTip/MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillName;

	private ReinforceFullScreenAnnounceUICtrl ReinforceUICtrl
	{
		get
		{
			if (m_reinforceScreenUICtrl == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("ReinforceLaPingPrefab"), transform);
				m_reinforceScreenUICtrl = gameObject.AddPrefabController<ReinforceFullScreenAnnounceUICtrl>();
				m_reinforceScreenUICtrl.ActionOnPlayEnd = TryFireEvent;
			}
			return m_reinforceScreenUICtrl;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_smallSkillState.SetActiveSafely(_1: false);
		m_bigSkillState.SetActiveSafely(_1: false);
	}

	public void DisplaySkillPullScreen(int _1, EAnnounceType _1, int _1, ProcessType _1, Action _1 = null)
	{
		TryFireEvent();
		m_onEnd = _1;
		switch (_1)
		{
		case EAnnounceType.None:
			TryFireEvent();
			return;
		case EAnnounceType.SouShenCard:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_02");
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
			m_skillName.text = configDataSouShenCardInfo.Name;
			m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSouShenCardInfo.RealIcon);
			m_smallSkillState.SetActiveSafely(_1: true);
			m_smallSkillState.SetToUIStateExtra("Show");
			float maxTweenDurationByUIState = m_smallSkillState.GetMaxTweenDurationByUIState("Show");
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState, TryFireEvent);
			return;
		}
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo == null)
		{
			TryFireEvent();
			return;
		}
		PlayActorVoice(_1, _1);
		switch (configDataSkillInfo.AnnounceFlag)
		{
		case 0:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_01");
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor2 != null && actor2.CharacterShowInfo != null)
			{
				m_characterEyeImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(actor2.CharacterShowInfo.EyesImage);
			}
			m_skillBigName.text = GetSkillName(_1, _1);
			string text2 = (TeamUtility.IsHostCamp(_1) ? "Left" : "Right");
			m_bigSkillState.SetActiveSafely(_1: true);
			m_bigSkillState.SetToUIStateExtra(text2);
			float maxTweenDurationByUIState3 = m_bigSkillState.GetMaxTweenDurationByUIState(text2);
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState3, TryFireEvent);
			break;
		}
		case 1:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_02");
			m_skillName.text = GetSkillName(_1, _1);
			m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
			m_smallSkillState.SetActiveSafely(_1: true);
			m_smallSkillState.SetToUIStateExtra("Show");
			float maxTweenDurationByUIState2 = m_smallSkillState.GetMaxTweenDurationByUIState("Show");
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState2, TryFireEvent);
			break;
		}
		case 2:
		{
			int num = 0;
			string text = string.Empty;
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor != null)
			{
				int num2 = BattleHelper._0024Uub(actor.CharacterShowInfo, configDataSkillInfo, _1);
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num2);
				if (configDataDramaBehavior != null)
				{
					num = configDataDramaBehavior.SkillAnnounce3CTimelineId;
					text = configDataDramaBehavior.Animation_3C;
				}
			}
			PlayWithDrama(_1, num, text);
			break;
		}
		case 3:
			ReinforceUICtrl.UpdateView(_1, configDataSkillInfo);
			break;
		default:
			TryFireEvent();
			break;
		}
	}

	private void PlayWithDrama(int _1, int _1, string _1)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/3CSkillAnnounceDrama.prefab");
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor == null || gameObject == null)
		{
			On3CSkillAnnounceTimelinePlayEnd(_1);
			return;
		}
		Vector3 originPosition = sceneActor.transform.position;
		Quaternion originRotation = sceneActor.transform.rotation;
		Vector3 timelineTargetPosition = Vector3.up * 100f;
		float num = 0f;
		if (Singleton<BattleSceneManager>.Instance.SceneOverlay.mLightTrm != null)
		{
			num = Singleton<BattleSceneManager>.Instance.SceneOverlay.mLightTrm.eulerAngles.y;
		}
		Vector3 timelineTargetEuler = Vector3.up * (num + 180f);
		DramaTimeline dramaTimeline = gameObject.GetComponent<DramaSequenceAnimationWrap>().Register();
		DramaPlayUnityTimeline dramaPlayUnityTimeline = dramaTimeline.FindDrama<DramaPlayUnityTimeline>();
		if (dramaPlayUnityTimeline != null)
		{
			dramaPlayUnityTimeline.TargetPosition = timelineTargetPosition;
			dramaPlayUnityTimeline.TargetEuler = timelineTargetEuler;
			dramaPlayUnityTimeline.Set("TimelineId", _1);
			dramaPlayUnityTimeline.ParseData();
		}
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = sceneActor;
			if (_1 != string.Empty)
			{
				dramaPlayAnimation.path = _1;
				dramaPlayAnimation.replaceName = _1;
			}
		}
		List<DramaCallFunction> list = dramaTimeline.FindDramas<DramaCallFunction>();
		if (list != null && list.Count > 0)
		{
			foreach (DramaCallFunction item in list)
			{
				if (item.Tag.Equals("Start"))
				{
					item.SetAction(delegate
					{
						Singleton<EventManager>.Instance._0024RNb(EventID.Battle_SkillAnnounceStart_3C);
						Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffectWithActorId(_1, false, false);
						sceneActor.transform.position = timelineTargetPosition;
						sceneActor.transform.rotation = Quaternion.Euler(timelineTargetEuler);
					});
				}
				else
				{
					if (!item.Tag.Equals("End"))
					{
						continue;
					}
					item.SetAction(delegate
					{
						Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffectWithActorId(_1, true, false);
						sceneActor.transform.position = originPosition;
						sceneActor.transform.rotation = originRotation;
						sceneActor.SetAnimatorTrigger("CutIdleImmTrigger");
						BattleSceneActorMultiForm battleSceneActorMultiForm = sceneActor as BattleSceneActorMultiForm;
						if (battleSceneActorMultiForm != null)
						{
							battleSceneActorMultiForm.Play3CEnd();
						}
					});
				}
			}
		}
		dramaTimeline.Start(() =>
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.Battle_SkillAnnounceEnd_3C);
			On3CSkillAnnounceTimelinePlayEnd(_1);
		});
	}

	private void On3CSkillAnnounceTimelinePlayEnd(int _1)
	{
		TryFireEvent();
	}

	private void TryFireEvent()
	{
		m_smallSkillState.SetActiveSafely(_1: false);
		m_bigSkillState.SetActiveSafely(_1: false);
		Singleton<TimerManager>.Instance.Stop(m_timerId);
		m_timerId = 0;
		if (m_onEnd != null)
		{
			Action onEnd = m_onEnd;
			m_onEnd = null;
			onEnd();
		}
	}

	private string GetSkillName(int _1, int _1)
	{
		string result = string.Empty;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			if (string.IsNullOrEmpty(configDataSkillInfo.AnotherNameStrKey))
			{
				result = ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey);
			}
			else if (Singleton<BattleManager>.Instance.isReportReplay || BattleLocalManager.Instance.IsReplaying || BattleStaticVar.isSpectator)
			{
				result = ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey);
			}
			else
			{
				result = ((!TeamUtility.IsHostCamp(_1)) ? ConfigDataUtils._0024kGb(configDataSkillInfo.AnotherNameStrKey) : ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey));
			}
		}
		return result;
	}

	private void PlayActorVoice(int _1, int _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor == null || sceneActor.BattleActorInfo == null)
		{
			return;
		}
		ConfigDataCharacterShowInfo characterShowInfo = sceneActor.BattleActorInfo.CharacterShowInfo;
		if (characterShowInfo == null)
		{
			return;
		}
		string text = string.Empty;
		foreach (SpecifySkillVoiceInfo specifySkillVoice in characterShowInfo.SpecifySkillVoiceList)
		{
			if (specifySkillVoice.SkillId == _1)
			{
				text = specifySkillVoice.Voice;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = characterShowInfo.DefaultSkillVoice;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AudioPlayUtility.Play3DSound(text, sceneActor.soundRoot);
		}
	}
}
