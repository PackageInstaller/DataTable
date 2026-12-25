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
				GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("ReinforceLaPingPrefab"), transform);
				m_reinforceScreenUICtrl = p.AddPrefabController<ReinforceFullScreenAnnounceUICtrl>();
				m_reinforceScreenUICtrl.ActionOnPlayEnd = TryFireEvent;
			}
			return m_reinforceScreenUICtrl;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_smallSkillState.SetActiveSafely(p2: false);
		m_bigSkillState.SetActiveSafely(p2: false);
	}

	public void DisplaySkillPullScreen(int p1, EAnnounceType p2, int p3, ProcessType p4, Action p5 = null)
	{
		TryFireEvent();
		m_onEnd = p5;
		switch (p2)
		{
		case EAnnounceType.None:
			TryFireEvent();
			return;
		case EAnnounceType.SouShenCard:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_02");
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p3);
			m_skillName.text = configDataSouShenCardInfo.Name;
			m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSouShenCardInfo.RealIcon);
			m_smallSkillState.SetActiveSafely(p2: true);
			m_smallSkillState.SetToUIStateExtra("Show");
			float maxTweenDurationByUIState = m_smallSkillState.GetMaxTweenDurationByUIState("Show");
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState, TryFireEvent);
			return;
		}
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
		if (configDataSkillInfo == null)
		{
			TryFireEvent();
			return;
		}
		PlayActorVoice(p1, p3);
		switch (configDataSkillInfo.AnnounceFlag)
		{
		case 0:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_01");
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(p1);
			if (actor2 != null && actor2.CharacterShowInfo != null)
			{
				m_characterEyeImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(actor2.CharacterShowInfo.EyesImage);
			}
			m_skillBigName.text = GetSkillName(p1, p3);
			string p9 = (TeamUtility.IsHostCamp(p1) ? "Left" : "Right");
			m_bigSkillState.SetActiveSafely(p2: true);
			m_bigSkillState.SetToUIStateExtra(p9);
			float maxTweenDurationByUIState3 = m_bigSkillState.GetMaxTweenDurationByUIState(p9);
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState3, TryFireEvent);
			break;
		}
		case 1:
		{
			AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_avatar_02");
			m_skillName.text = GetSkillName(p1, p3);
			m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
			m_smallSkillState.SetActiveSafely(p2: true);
			m_smallSkillState.SetToUIStateExtra("Show");
			float maxTweenDurationByUIState2 = m_smallSkillState.GetMaxTweenDurationByUIState("Show");
			m_timerId = Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState2, TryFireEvent);
			break;
		}
		case 2:
		{
			int p6 = 0;
			string p7 = string.Empty;
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
			if (actor != null)
			{
				int p8 = BattleHelper._0024Gvb(actor.CharacterShowInfo, configDataSkillInfo, p4);
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p8);
				if (configDataDramaBehavior != null)
				{
					p6 = configDataDramaBehavior.SkillAnnounce3CTimelineId;
					p7 = configDataDramaBehavior.Animation_3C;
				}
			}
			PlayWithDrama(p1, p6, p7);
			break;
		}
		case 3:
			ReinforceUICtrl.UpdateView(p1, configDataSkillInfo);
			break;
		default:
			TryFireEvent();
			break;
		}
	}

	private void PlayWithDrama(int p1, int p2, string p3)
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/3CSkillAnnounceDrama.prefab");
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (sceneActor == null || gameObject == null)
		{
			On3CSkillAnnounceTimelinePlayEnd(p2);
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
			dramaPlayUnityTimeline.Set("TimelineId", p2);
			dramaPlayUnityTimeline.ParseData();
		}
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = sceneActor;
			if (p3 != string.Empty)
			{
				dramaPlayAnimation.path = p3;
				dramaPlayAnimation.replaceName = p3;
			}
		}
		List<DramaCallFunction> list = dramaTimeline.FindDramas<DramaCallFunction>();
		if (list != null && list.Count > 0)
		{
			foreach (DramaCallFunction item in list)
			{
				if (item.Tag.Equals("Start"))
				{
					item.SetAction((Dictionary<string, object> dictionary) =>
					{
						Singleton<EventManager>.Instance._0024bOb(EventID.Battle_SkillAnnounceStart_3C);
						Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffectWithActorId(p1, p2: false);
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
					item.SetAction((Dictionary<string, object> dictionary) =>
					{
						Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffectWithActorId(p1, p2: true);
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
			Singleton<EventManager>.Instance._0024bOb(EventID.Battle_SkillAnnounceEnd_3C);
			On3CSkillAnnounceTimelinePlayEnd(p2);
		});
	}

	private void On3CSkillAnnounceTimelinePlayEnd(int p1)
	{
		TryFireEvent();
	}

	private void TryFireEvent()
	{
		m_smallSkillState.SetActiveSafely(p2: false);
		m_bigSkillState.SetActiveSafely(p2: false);
		Singleton<TimerManager>.Instance.Stop(m_timerId);
		m_timerId = 0;
		if (m_onEnd != null)
		{
			Action onEnd = m_onEnd;
			m_onEnd = null;
			onEnd();
		}
	}

	private string GetSkillName(int p1, int p2)
	{
		string result = string.Empty;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
		if (configDataSkillInfo != null)
		{
			if (string.IsNullOrEmpty(configDataSkillInfo.AnotherNameStrKey))
			{
				result = ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey);
			}
			else if (Singleton<BattleManager>.Instance.isReportReplay || BattleLocalManager.Instance.IsReplaying || BattleStaticVar.isSpectator)
			{
				result = ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey);
			}
			else
			{
				result = ((!TeamUtility.IsHostCamp(p1)) ? ConfigDataUtils._0024Shb(configDataSkillInfo.AnotherNameStrKey) : ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
			}
		}
		return result;
	}

	private void PlayActorVoice(int p1, int p2)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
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
			if (specifySkillVoice.SkillId == p2)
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
