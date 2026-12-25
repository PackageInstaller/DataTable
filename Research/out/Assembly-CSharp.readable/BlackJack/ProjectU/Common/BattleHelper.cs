using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public static class BattleHelper
{
	private static readonly List<int> _0024xcb = new List<int> { 14, 30, 27, 80, 98, 100 };

	public static IEnumerable<int> otherProcessTypeIter => _0024xcb;

	public static bool _0024Bvb(this BattleTeamBase p1)
	{
		if (p1 is BattleTeamPlayer battleTeamPlayer)
		{
			return battleTeamPlayer._0024zIA();
		}
		return true;
	}

	public static bool _0024cvb(this BattleTeamBase p1)
	{
		if (TeamUtility.IsFriendTeamType(p1._0024VHA()))
		{
			return true;
		}
		return false;
	}

	public static bool _0024Cvb(this ActorSkillBase p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC()).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public static bool _0024dvb(this ConfigDataBattleSceneInfo p1)
	{
		return p1?.AllProbablySceneActionInfos.Exists((ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo) => configDataBattleSceneActionInfo.ActionType == BattleSceneActionType.BattleSceneActionType_CloseLoadingUI) ?? false;
	}

	public static IEnumerable<int> _0024Dvb(this ConfigDataBattleSceneInfo p1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (p1.PreBattleSceneId != 0)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.PreBattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int item2 in configDataBattleSceneInfo._0024Dvb())
				{
					hashSet.Add(item2);
				}
			}
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in p1.CharActorSetups)
		{
			hashSet.Add(charActorSetup.CharacterId);
		}
		foreach (ConfigDataBattleSceneActionInfo allProbablySceneActionInfo in p1.AllProbablySceneActionInfos)
		{
			if (allProbablySceneActionInfo.ActionType == BattleSceneActionType.BattleSceneActionType_Summon)
			{
				int item = allProbablySceneActionInfo.Param1.get_Item(2);
				hashSet.Add(item);
			}
			else
			{
				if (allProbablySceneActionInfo.ActionType != BattleSceneActionType.BattleSceneActionType_SummonNear)
				{
					continue;
				}
				foreach (int item3 in allProbablySceneActionInfo.Param4)
				{
					hashSet.Add(item3);
				}
			}
		}
		if (p1.PostBattleSceneId != 0)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.PostBattleSceneId);
			if (configDataBattleSceneInfo2 != null)
			{
				foreach (int item4 in configDataBattleSceneInfo2._0024Dvb())
				{
					hashSet.Add(item4);
				}
			}
		}
		return hashSet;
	}

	public static bool _0024evb(int p1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		if (configDataActorBufInfo == null || configDataActorBufInfo.SkillPipeline)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataDramaBehavior(configDataActorBufInfo.TriggerBehaviorId) == null)
		{
			return false;
		}
		return true;
	}

	public static ProcessClip _0024Evb(SceneActorBase p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		if (!_0024evb(p2))
		{
			return null;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(configDataActorBufInfo.TriggerBehaviorId);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p1.DramaContainer._0024VUb(configDataDramaBehavior.Animation);
		if (dramaSequenceAnimationWrap == null && !string.IsNullOrEmpty(configDataDramaBehavior.Path))
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataDramaBehavior.Path);
			if (gameObject != null)
			{
				dramaSequenceAnimationWrap = gameObject.GetComponent<DramaSequenceAnimationWrap>();
			}
		}
		if (dramaSequenceAnimationWrap == null)
		{
			return null;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(p1);
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = p1;
			dramaPlayAnimation.blendIdleTrigger = true;
		}
		List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
		for (int i = 0; i < list.Count; i++)
		{
			if (i < configDataDramaBehavior.CastEffect.Count)
			{
				DramaPlayEfx dramaPlayEfx = list.get_Item(i);
				dramaPlayEfx.Set("efxId", configDataDramaBehavior.CastEffect.get_Item(i));
				dramaPlayEfx.Set("addActorContainer", p2: true);
				dramaPlayEfx.AddActorId(p1.ActorId);
				dramaPlayEfx.SetOwnerActorId(p1.ActorId);
				dramaPlayEfx.ParseData();
			}
		}
		DramaSkillPullScreen dramaSkillPullScreen = dramaTimeline.FindDrama<DramaSkillPullScreen>();
		if (dramaSkillPullScreen != null)
		{
			dramaSkillPullScreen.Set("buffId", p2);
			dramaSkillPullScreen.Set("characterId", p1.CharacterId);
			dramaSkillPullScreen.Set("actorId", p1.ActorId);
			dramaSkillPullScreen.Set("processType", ProcessType.ProcessType_None);
			dramaSkillPullScreen.ParseData();
		}
		return WaitDramaTimelineProcessClip.Create(dramaTimeline);
	}

	public static DramaTimeline _0024fvb(SceneActorBase p1, string p2, IList<int> p3, bool p4, ProcessType p5)
	{
		return _0024Fvb(p1, p2, p3, p4, EAnnounceType.None, 0, 0, p8: false, p5, null);
	}

	public static DramaTimeline _0024Fvb(SceneActorBase p1, string p2, IList<int> p3, bool p4, EAnnounceType p5, int p6, int p7, bool p8, ProcessType p9, Action p10)
	{
		DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		if (!string.IsNullOrEmpty(p2))
		{
			DramaSequence dramaSequence = new DramaSequence();
			DramaPlayAnimation dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			dramaPlayAnimation.actor = p1;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaPlayAnimation.replaceName = p2;
			dramaPlayAnimation.blendIdleTrigger = true;
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		if (p3 != null)
		{
			for (int i = 0; i < p3.Count; i++)
			{
				DramaSequence dramaSequence2 = new DramaSequence();
				DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence2.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				dramaPlayEfx.Set("efxId", p3.get_Item(i));
				dramaPlayEfx.Set("addActorContainer", p2: true);
				dramaPlayEfx.AddActorId(p1.ActorId);
				dramaPlayEfx.ParseData();
				dramaTimeline.AddDramaSequence(dramaSequence2);
			}
		}
		if (p4)
		{
			DramaSequence dramaSequence3 = new DramaSequence();
			((DramaCallFunction)dramaSequence3.CreateDrama(DramaBase.E_DramaType.E_CallFunction)).SetAction((Dictionary<string, object> dictionary) =>
			{
				Singleton<BattleSceneManager>.Instance.EnableSceneOverlay(0.45f, 0.2f, 0.9f, 0.2f);
			});
			dramaTimeline.AddDramaSequence(dramaSequence3);
		}
		if (p5 != EAnnounceType.None)
		{
			DramaSequence dramaSequence4 = new DramaSequence();
			DramaCallFunction dramaCallFunction = (DramaCallFunction)dramaSequence4.CreateDrama(DramaBase.E_DramaType.E_CallFunction);
			DramaBreak breakDrama = (DramaBreak)dramaSequence4.CreateDrama(DramaBase.E_DramaType.E_DramaBreak);
			if (dramaCallFunction != null && breakDrama != null)
			{
				breakDrama.Set("breakTimeline", p2: true);
				breakDrama.ParseData();
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					if (p8)
					{
						BattlePerformUITask.Instance.PullSkillScreen(p1.BattleActorInfo.ActorId, p5, p6, p9, () =>
						{
							if (p10 != null)
							{
								p10();
							}
							breakDrama.Continue();
						});
					}
					else if ((p5 == EAnnounceType.SkillChange || p5 == EAnnounceType.PassiveSkillChange) && p7 <= 0)
					{
						p10?.Invoke();
						breakDrama.Continue();
					}
					else
					{
						BattlePerformUITask.Instance.ShowAnnounce(p1.ActorId, p5, p6, p7, () =>
						{
							p10?.Invoke();
							breakDrama.Continue();
						});
					}
				});
			}
			dramaTimeline.AddDramaSequence(dramaSequence4);
		}
		return dramaTimeline;
	}

	public static ProcessType _0024gvb(NormalActDelayContainer.ActType p1)
	{
		return p1 switch
		{
			NormalActDelayContainer.ActType.ProcessType_NormalAttack => ProcessType.ProcessType_NormalAttack, 
			NormalActDelayContainer.ActType.ProcessType_NormalAttackFast => ProcessType.ProcessType_NormalAttackFast, 
			NormalActDelayContainer.ActType.ProcessType_NormalChasingStrike => ProcessType.ProcessType_NormalChasingStrike, 
			NormalActDelayContainer.ActType.ProcessType_NormalChasingStrikeFast => ProcessType.ProcessType_NormalChasingStrikeFast, 
			NormalActDelayContainer.ActType.ProcessType_NormalDoubleHit => ProcessType.ProcessType_NormalDoubleHit, 
			NormalActDelayContainer.ActType.ProcessType_NormalFightBack => ProcessType.ProcessType_NormalFightBack, 
			_ => ProcessType.ProcessType_None, 
		};
	}

	public static int _0024Gvb(ConfigDataCharacterShowInfo p1, ConfigDataSkillInfo p2, ProcessType p3, ActionProcessAttackBase p4 = null)
	{
		if (p2 == null || p1 == null)
		{
			return -1;
		}
		ConfigDataSkillInfo configDataSkillInfo = _0024hvb(p2, p1.OwnerCharId);
		switch (p3)
		{
		case ProcessType.ProcessType_NormalAttack:
		case ProcessType.ProcessType_NormalAttackFast:
			return _0024Hvb(configDataSkillInfo.NormalAttackBehaviorIds, p1);
		case ProcessType.ProcessType_NormalFightBack:
			return _0024Hvb(configDataSkillInfo.FightBackBehaviorIds, p1);
		case ProcessType.ProcessType_NormalDoubleHit:
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			return _0024Hvb(configDataSkillInfo.DoubleHitBehaviorIds, p1);
		case ProcessType.ProcessType_NormalChasingStrike:
			return _0024Hvb(configDataSkillInfo.ChasingStrikeBehaviorIds, p1);
		case ProcessType.ProcessType_CastSkill:
			return _0024Hvb(configDataSkillInfo.CastSkillBehaviorIds, p1);
		case ProcessType.ProcessType_CooperateAttack:
		{
			if (p4 is ActionProcessCooperateProcess { m_processSkillId: not 0 } actionProcessCooperateProcess)
			{
				return _0024Hvb(ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(actionProcessCooperateProcess.m_processSkillId).DramaBehviorIds, null);
			}
			ConfigDataCooperateAttackPerformance configDataCooperateAttackPerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(p2.ID);
			if (configDataCooperateAttackPerformance != null)
			{
				return _0024Hvb(configDataCooperateAttackPerformance.DramaBehviorIds, p1);
			}
			break;
		}
		}
		return -1;
	}

	public static ConfigDataSkillInfo _0024hvb(ConfigDataSkillInfo p1, int p2)
	{
		if (!ConfigDataLoader.Instance.IsSouShenWeaponSkill(p1.ID))
		{
			return p1;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		if (configDataCharacterInfo != null)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId);
			if (configDataSkillInfo != null)
			{
				return configDataSkillInfo;
			}
		}
		return p1;
	}

	private static int _0024Hvb(List<int> p1, ConfigDataCharacterShowInfo p2)
	{
		if (p2 != null)
		{
			foreach (int item in p1)
			{
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(item);
				if (configDataDramaBehavior != null && configDataDramaBehavior.CharacterShowIds.Contains(p2.ID))
				{
					return configDataDramaBehavior.ID;
				}
			}
		}
		if (p1.Count > 0)
		{
			return p1.get_Item(0);
		}
		return -1;
	}

	public static void _0024ivb(DramaPlayEfx p1, int p2)
	{
		if (p2 < 0)
		{
			p1.Set("efxId", ConstDefine.m_commonHitEfx);
		}
		else
		{
			p1.Set("efxId", p2);
		}
	}

	public static int _0024Ivb(this ActorSkillBase p1)
	{
		return (int)(long)p1._0024PdA() / 10;
	}

	public static int _0024jvb(this IStaticActor p1)
	{
		return (int)(long)p1._0024rgC() / 10;
	}

	public static void _0024Jvb(ActionProcessSummon p1, int p2, bool p3, Action p4, bool p5 = false)
	{
		if (p5 && (!(p1.m_actor is BattleActorFacilitie) || BattleSceneActorManager.Instance.GetSceneActor(p1.m_actor._0024wgC()) != null))
		{
			return;
		}
		if (p1.m_actor is BattleActorWeatherBuf || p1.m_actor is BattleActorEnclosureBuf)
		{
			if (p4 != null)
			{
				p4();
			}
			return;
		}
		int actorId = p1.m_actor._0024wgC();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor((p1.m_owner != null) ? p1.m_owner._0024wgC() : 0);
		int p6 = 0;
		if (actor != null)
		{
			p6 = _0024wvb(p1.m_actor._0024mGC(), actor.CharacterShowId);
		}
		BattleActorInfo battleActorInfo = BattleActorInfoManager.Instance.UpdateBattleActorInfo((BattleActorChar)p1.m_actor, p6);
		if (battleActorInfo == null)
		{
			Debug.LogError("初始化ActorInfo失败， ActorId: " + p1.m_actor._0024wgC());
			p4();
			return;
		}
		if (p1.m_fixedDir.HasValue)
		{
			Grid2D value = p1.m_fixedDir.Value;
			battleActorInfo.Dir = new Vector3(value.m_x, 0f, value.m_y).normalized;
		}
		else if (p1.m_faced.HasValue)
		{
			Grid2D grid2D = Grid2D._0024KFb(p1.m_faced.Value, battleActorInfo.RawLocation);
			battleActorInfo.Dir = new Vector3(grid2D.m_x, 0f, grid2D.m_y).normalized;
		}
		else if (p1.m_actor._0024FFC() && actor != null && actor.ActorId != battleActorInfo.ActorId)
		{
			battleActorInfo.Dir = actor.Dir;
		}
		else
		{
			switch (p1.m_actor._0024hGC())
			{
			case BattleDir.BattleDir_Right:
				battleActorInfo.Dir = Vector3.right;
				break;
			case BattleDir.BattleDir_Down:
				battleActorInfo.Dir = -Vector3.forward;
				break;
			case BattleDir.BattleDir_Left:
				battleActorInfo.Dir = -Vector3.right;
				break;
			case BattleDir.BattleDir_Up:
				battleActorInfo.Dir = Vector3.forward;
				break;
			}
		}
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.GetSceneActor(battleActorInfo.ActorId);
		BattleSceneFacilitie battleSceneFacilitie = sceneActorBase as BattleSceneFacilitie;
		if (sceneActorBase != null && (battleSceneFacilitie == null || !battleSceneFacilitie.IsPendingSummon))
		{
			p4();
			return;
		}
		if (sceneActorBase == null)
		{
			sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(battleActorInfo, p2: false);
		}
		if (p1.m_actor is BattleActorFacilitie)
		{
			((BattleSceneFacilitie)sceneActorBase).SetPendingSummon(p5);
			if (!p5)
			{
				if (!p3)
				{
					_0024kvb(p1, sceneActorBase);
				}
				p4();
			}
			return;
		}
		if (p1.m_actor is BattleActorGroundBuf || p1.m_actor is BattleActorWeatherBuf || p1.m_actor is BattleActorEnclosureBuf)
		{
			p4();
			return;
		}
		if (p3)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ShowSceneActorBlood, actorId);
			p4();
			return;
		}
		if (p1.m_rushStartLocation.HasValue)
		{
			sceneActorBase.SetActorPosition(p1.m_rushStartLocation.Value);
		}
		if (BattleStaticVar.isInCutSceneState || BattleStaticVar.isPerformanceBattle)
		{
			string storyIdle = sceneActorBase.BattleActorInfo.CharacterShowInfo.StoryIdle;
			if (!string.IsNullOrEmpty(storyIdle))
			{
				sceneActorBase.SetClipOverrideName(sceneActorBase.AnimCtrl.normalIdleClipName, EIdleOverridePriority.CutScene, storyIdle);
			}
		}
		DramaTimeline dramaTimeline = _0024Kvb(p1, sceneActorBase, p2);
		if (dramaTimeline == null)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ShowSceneActorBlood, actorId);
			p4();
			return;
		}
		dramaTimeline.Start(() =>
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ShowSceneActorBlood, actorId);
			p4();
		});
	}

	private static void _0024kvb(ActionProcessSummon p1, SceneActorBase p2)
	{
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p2.DramaContainer._0024VUb("Summon");
		if (!(dramaSequenceAnimationWrap != null))
		{
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(p2);
		foreach (DramaPlayAnimation item in dramaTimeline.FindDramas<DramaPlayAnimation>())
		{
			if (item != null)
			{
				item.actor = p2;
				item.blendIdleTrigger = true;
			}
		}
		foreach (DramaPlayEfx item2 in dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			item2.AddActorId(p2.ActorId);
		}
		dramaTimeline.Start();
	}

	private static DramaTimeline _0024Kvb(ActionProcessSummon p1, SceneActorBase p2, int p3)
	{
		DramaTimeline dramaTimeline = null;
		if (!p2.BattleActorInfo.IsVisible)
		{
			return null;
		}
		if (p1.m_fadeInEffectId.HasValue)
		{
			if (p1.m_fadeInEffectId.Value == 3)
			{
				DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p2.DramaContainer._0024VUb("Summon");
				if (dramaSequenceAnimationWrap != null)
				{
					dramaTimeline = dramaSequenceAnimationWrap.Register(p2);
				}
			}
			else if (p1.m_fadeInEffectId.Value == 4)
			{
				return null;
			}
		}
		else
		{
			DramaSequenceAnimationWrap dramaSequenceAnimationWrap2 = p2.DramaContainer._0024VUb("Summon");
			if (dramaSequenceAnimationWrap2 != null)
			{
				dramaTimeline = dramaSequenceAnimationWrap2.Register(p2);
			}
		}
		if (dramaTimeline == null)
		{
			dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
			DramaSequence dramaSequence = new DramaSequence();
			dramaTimeline.AddDramaSequence(dramaSequence);
			DramaCallFunction dramaCallFunction = (DramaCallFunction)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_CallFunction);
			if (p1.m_fadeInEffectId == 1)
			{
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					p2.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
					p2.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.GraduallyShow;
				});
			}
			else if (p1.m_fadeInEffectId == 2 || p1.m_fadeInEffectId.GetValueOrDefault() == 0)
			{
				DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				int p4 = ((p3 > 0) ? p3 : ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId));
				string text = _0024lvb(p2);
				if (!string.IsNullOrEmpty(text))
				{
					dramaPlayEfx.Set("efxPath", text);
				}
				dramaPlayEfx.Set("efxId", p4);
				dramaPlayEfx.AddActorId(p2.ActorId);
				dramaPlayEfx.ParseData();
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					p2.SceneActorMaterialHandle.IsSummon = true;
				});
			}
			else if (ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1.m_fadeInEffectId.GetValueOrDefault()) != null)
			{
				DramaPlayEfx dramaPlayEfx2 = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				int valueOrDefault = p1.m_fadeInEffectId.GetValueOrDefault();
				string text2 = _0024lvb(p2);
				if (!string.IsNullOrEmpty(text2))
				{
					dramaPlayEfx2.Set("efxPath", text2);
				}
				dramaPlayEfx2.Set("efxId", valueOrDefault);
				dramaPlayEfx2.AddActorId(p2.ActorId);
				dramaPlayEfx2.ParseData();
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					p2.SceneActorMaterialHandle.IsSummon = true;
				});
			}
			DramaDelayTime dramaDelayTime = (DramaDelayTime)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
			dramaDelayTime.Set("duration", 1f);
			dramaDelayTime.ParseData();
		}
		else
		{
			DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
			if (dramaPlayAnimation != null)
			{
				dramaPlayAnimation.actor = p2;
				dramaPlayAnimation.blendIdleTrigger = true;
			}
			List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
			string text3 = _0024lvb(p2);
			foreach (DramaPlayEfx item in list)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					item.Set("efxPath", text3);
				}
				item.AddActorId(p2.ActorId);
			}
		}
		return dramaTimeline;
	}

	private static string _0024lvb(SceneActorBase p1)
	{
		if (!BattleCardGameHelper.IsCardGame() || p1.BattleActorInfo == null)
		{
			return string.Empty;
		}
		if (!(p1.BattleActorInfo.BattleActor is BattleActorSouShenCharacterBase))
		{
			return string.Empty;
		}
		bool flag = p1.BattleActorInfo.ControllerId == BattleStaticVar.hostTeamControllerId;
		p1.SetActiveSafely(p2: false);
		Singleton<TimerManager>.Instance.Start(1.27f, () =>
		{
			p1.SetActiveSafely(p2: true);
		});
		if (!flag)
		{
			return ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_CallCard_Hong);
		}
		return ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_CallCard_Lan);
	}

	public static int _0024Lvb(BattleType p1)
	{
		switch (p1)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(GameStaticVar.gamePlayer._0024KKd(1))?.EnergyFail ?? 0;
		case BattleType.BattleType_SecretsCreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(GameStaticVar.gamePlayer._0024KKd(0));
			if (configDataCreateLifeLevelInfo != null)
			{
				if (!BattleStaticVar.isOnlineBattle)
				{
					return configDataCreateLifeLevelInfo.EnergyFail;
				}
				return configDataCreateLifeLevelInfo.TeamRetreatEnergy;
			}
			return 0;
		}
		case BattleType.BattleType_SecretsSpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(GameStaticVar.gamePlayer._0024KKd(0));
			if (configDataSpiritLightLevelInfo != null)
			{
				if (!BattleStaticVar.isOnlineBattle)
				{
					return configDataSpiritLightLevelInfo.EnergyFail;
				}
				return configDataSpiritLightLevelInfo.TeamRetreatEnergy;
			}
			return 0;
		}
		case BattleType.BattleType_SecretsArrestWarrant:
			return ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(GameStaticVar.gamePlayer._0024KKd(0))?.EnergyFail ?? 0;
		case BattleType.BattleType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(GameStaticVar.gamePlayer._0024KKd(0));
			if (configDataExpInstanceLevelInfo != null)
			{
				if (!BattleStaticVar.isOnlineBattle)
				{
					return configDataExpInstanceLevelInfo.EnergyFail;
				}
				return configDataExpInstanceLevelInfo.TeamRetreatEnergy;
			}
			return 0;
		}
		case BattleType.BattleType_Rift:
			return ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(GameStaticVar.gamePlayer._0024KKd(0))?.EnergyFail ?? 0;
		case BattleType.BattleType_OldRegion:
		case BattleType.BattleType_OldRegionTeam:
		{
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(GameStaticVar.gamePlayer._0024KKd(0));
			if (configDataOldRegionLevelInfo != null)
			{
				if (!BattleStaticVar.isOnlineBattle)
				{
					return configDataOldRegionLevelInfo.EnergyFail;
				}
				return configDataOldRegionLevelInfo.TeamRetreatEnergy;
			}
			return 0;
		}
		default:
			return 0;
		}
	}

	public static int _0024mvb(ActorSign p1, ActorSign p2)
	{
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(p1, p2);
		if (actorSignRestrainedMult > Fix64.Zero)
		{
			return 1;
		}
		if (!(actorSignRestrainedMult == Fix64.Zero))
		{
			return -1;
		}
		return 0;
	}

	public static int _0024Mvb(ActorSkillBase p1, BattleActorChar p2, ActorSign? p3 = null)
	{
		if (p1 == null)
		{
			return 0;
		}
		Fix64 fix = p1._0024zCA(p2, p3);
		if (fix > Fix64.Zero)
		{
			return 1;
		}
		if (!(fix == Fix64.Zero))
		{
			return -1;
		}
		return 0;
	}

	public static void _0024nvb(int p1, Grid2D p2, bool p3 = true)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (sceneActor != null && Grid2D._0024HFb(sceneActor.BattleActorInfo.RawLocation, p2))
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(16);
			if (p3)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataConfigableConst.Value,
					ActorId = sceneActor.ActorId,
					Offset = Vector3.zero
				});
			}
			Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(null);
			sceneActor.SetActorPosition(p2, p2: true);
			sceneActor.BattleActorInfo._0024vTb(p2);
			sceneActor.BattleActorInfo._0024VTb();
			sceneActor.UpdateActorPhysicalDir(sceneActor.BattleActorInfo.Dir);
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(p1);
		}
		BattleSceneActor battleSceneActor = sceneActor as BattleSceneActor;
		if (battleSceneActor != null && battleSceneActor.IsGuardIdle && sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null)
		{
			Grid2D? grid2D = sceneActor.BattleActorInfo.BattleActor._0024xi();
			if (grid2D.HasValue)
			{
				battleSceneActor.LookAtGrid2D(Grid2D._0024kFb(sceneActor.BattleActorInfo.Location, grid2D.Value));
			}
		}
	}

	public static bool _0024Nvb(ConfigDataActorBufInfo p1, FightLogicFlag p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.HasFightLogicFlag(p2))
		{
			return true;
		}
		if (p1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			for (int i = 0; i < p1.FuncParams.Count; i++)
			{
				if (_0024Nvb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.FuncParams.get_Item(i)), p2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool _0024ovb(ConfigDataActorBufInfo p1, BufFuncType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.FuncType == p2)
		{
			return true;
		}
		if (p1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			for (int i = 0; i < p1.FuncParams.Count; i++)
			{
				if (_0024ovb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.FuncParams.get_Item(i)), p2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool _0024Ovb(BattleType p1, int p2)
	{
		if (p1 == BattleType.BattleType_WayPointEvent || p1 == BattleType.BattleType_WayPointRandomEvent)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = _0024pvb(p1, p2);
			if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataWayPointEventInfo _0024pvb(BattleType p1, int p2)
	{
		if (p1 == BattleType.BattleType_WayPointEvent || p1 == BattleType.BattleType_WayPointRandomEvent)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = null;
			foreach (KeyValuePair<int, ConfigDataWayPointEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointEventInfo())
			{
				if (item.Value.FuncTypeParam == p2)
				{
					configDataWayPointEventInfo = item.Value;
					break;
				}
			}
			if (configDataWayPointEventInfo != null && (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Battle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_DirectBattle || configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Monster))
			{
				return configDataWayPointEventInfo;
			}
		}
		return null;
	}

	public static ConfigDataUnrealSeaLevelInfo _0024Pvb(BattleType p1, int p2)
	{
		if (p1 == BattleType.BattleType_UnrealSea)
		{
			ConfigDataUnrealSeaLevelInfo result = null;
			foreach (KeyValuePair<int, ConfigDataUnrealSeaLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaLevelInfo())
			{
				if (item.Value.BattleSceneId == p2)
				{
					result = item.Value;
					break;
				}
			}
			return result;
		}
		return null;
	}

	public static bool _0024qvb()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		ConfigDataStrategyInfo configDataStrategyInfo = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(configDataBattleSceneInfo.Strategy);
		if (configDataStrategyInfo == null)
		{
			return false;
		}
		return !configDataStrategyInfo.Strategies.IsNullOrEmpty();
	}

	public static bool _0024Qvb()
	{
		if (BattleStaticVar.isTeamUpMode)
		{
			return false;
		}
		if (Singleton<BattleManager>.Instance.isReportReplay && Singleton<BattleManager>.Instance.replayContext.reportSource == 11)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataDanmuShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDanmuShowInfo())
		{
			if (item.Value.BattleType == BattleStaticVar.battleType)
			{
				return item.Value.IsEnable;
			}
		}
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			return BattleReportWallUtil.IsShowCurReportDanmoku;
		}
		return false;
	}

	public static bool _0024rvb()
	{
		if (PlayerPrefs.GetInt("BattleDanmuState", 1) == 1)
		{
			return true;
		}
		return false;
	}

	public static void _0024Rvb(bool p1)
	{
		PlayerPrefs.SetInt("BattleDanmuState", p1 ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static bool _0024svb()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataStrategyInfo(configDataBattleSceneInfo.Strategy)?.IsUseSystemDanmu ?? false;
	}

	public static List<DanmakuEntry> _0024Svb(ConfigDataBattleSceneInfo p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		ConfigDataStrategyInfo configDataStrategyInfo = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(p1.Strategy);
		if (configDataStrategyInfo == null)
		{
			return null;
		}
		List<DanmakuEntry> list = new List<DanmakuEntry>();
		int num = 1;
		foreach (int danmu in configDataStrategyInfo.DanmuList)
		{
			if (danmu == 0)
			{
				num++;
			}
			else if (num == p2)
			{
				ConfigDataDanmuInfo configDataDanmuInfo = ConfigDataLoader.Instance.GetConfigDataDanmuInfo(danmu);
				if (configDataDanmuInfo != null)
				{
					list.Add(new DanmakuEntry
					{
						Content = ConfigDataUtils._0024Shb(configDataDanmuInfo.DescStrKey)
					});
				}
			}
		}
		return list;
	}

	public static bool _0024tvb()
	{
		if (_0024uvb())
		{
			return false;
		}
		return BattleStaticVar.battleSceneConfig?.CanAutoContinue ?? false;
	}

	public static int _0024Tvb()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_battleTurnCount;
				}
			}
		}
		return 0;
	}

	public static bool _0024uvb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && !_0024vvb())
		{
			return _0024Uvb();
		}
		return true;
	}

	public static bool _0024Uvb()
	{
		return BattleStaticVar.battleType._0024nEb();
	}

	public static bool _0024vvb(bool p1 = true)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld)
		{
			if (p1)
			{
				return BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby;
			}
			return false;
		}
		return true;
	}

	public static bool _0024Vvb()
	{
		bool result = false;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null && Singleton<BattleManager>.Instance.mainBattle._0024ded() != null)
		{
			result = true;
		}
		return result;
	}

	public static int _0024wvb(int p1, int p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			for (int i = 0; i < configDataCharacterInfo.SummonOverrideShowIds.Count; i++)
			{
				if (p2 == configDataCharacterInfo.SummonOverrideShowIds.get_Item(i).SummonerShowId)
				{
					return configDataCharacterInfo.SummonOverrideShowIds.get_Item(i).CreatureShowId;
				}
			}
		}
		return 0;
	}

	public static bool _0024Wvb()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.replayContext != null && Singleton<BattleManager>.Instance.replayContext.reportSource == 11)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattleAttack || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect || BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_SouShenMonsterRefiner || BattleStaticVar.battleType == BattleType.BattleType_SouShenBoss)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_XiyouBoss || BattleStaticVar.battleType == BattleType.BattleType_XiyouStory || BattleStaticVar.battleType == BattleType.BattleType_XiyouStoryBoss)
		{
			return false;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_BotGame || BattleStaticVar.battleType == BattleType.BattleType_BotGameReward || BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld || BattleStaticVar.battleType == BattleType.BattleType_BotGameRewardOldWorld)
		{
			return false;
		}
		if ((!BattleStaticVar.isOnlineBattle || (!BattleStaticVar.isTeamUpMode && BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby)) && (!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.isReportReplay) && BattleStaticVar.battleType != BattleType.BattleType_ArenaAttack)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_SouShenPVPFast;
		}
		return true;
	}

	public static bool _0024xvb(ConfigDataBattleSceneInfo p1, BattleRecord p2)
	{
		if (p1.PostBattleSceneId > 0 && p2 != null)
		{
			return p2._0024hfb(BattleStaticVar.hostUserId);
		}
		return false;
	}

	public static bool _0024Xvb(int p1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
		if (actor != null)
		{
			if (!actor._0024FUb())
			{
				return actor.IsVisible;
			}
			return true;
		}
		return true;
	}

	public static bool _0024yvb(ProcessType p1)
	{
		return _0024xcb.Contains((int)p1);
	}

	public static int _0024Yvb()
	{
		int num = 0;
		if (GameStaticVar.gamePlayer != null && GameStaticVar.playerContext != null)
		{
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = GameStaticVar.gamePlayer._0024vBe();
			if (guildBattleAttackBattleInfo != null)
			{
				num = (int)(guildBattleAttackBattleInfo.BattleExpiredTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds;
				if (num <= 0)
				{
					Debug.LogErrorFormat("对战已超时，BattleExpiredTime:{0}, ServerTime: {1}", guildBattleAttackBattleInfo.BattleExpiredTime, GameStaticVar.playerContext.GetCurrServerTime());
				}
			}
			else
			{
				num = -1;
			}
		}
		return num;
	}

	public static bool _0024zvb()
	{
		Debug.Log($"FriendHelperActiveCheck");
		return true;
	}

	public static bool _0024Zvb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_YunShan)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_YunShanReview;
		}
		return true;
	}

	public static bool _0024aVb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby;
		}
		return true;
	}

	public static bool _0024AVb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_SelfBuildSect)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect_DefenceTest;
		}
		return true;
	}

	public static bool _0024bVb()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_FengShen;
	}

	public static bool _0024BVb()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_GDTribulation;
	}

	public static bool _0024cVb(int p1)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle)
		{
			return false;
		}
		if (Singleton<BattleManager>.Instance.mainBattle is IRelicBattleEnv relicBattleEnv)
		{
			return relicBattleEnv._0024BGd(p1);
		}
		return false;
	}

	public static CharacterDetailDataType _0024CVb()
	{
		if (_0024AVb())
		{
			return CharacterDetailDataType.SBSect;
		}
		if (_0024EVb() != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return CharacterDetailDataType.EquipSeparator;
		}
		return CharacterDetailDataType.Normal;
	}

	public static bool _0024dVb(ControllerId p1, int p2, Grid2D p3)
	{
		foreach (BattleGrid item in Singleton<BattleManager>.Instance.mainBattle._0024mad(p1, p2))
		{
			if (Grid2D._0024hFb(new Grid2D(item._0024PfC(), item._0024qfC()), p3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024DVb()
	{
		BattleType battleType = BattleStaticVar.battleType;
		if (battleType != BattleType.BattleType_XiyouStory && battleType != BattleType.BattleType_XiyouStoryBoss)
		{
			return battleType == BattleType.BattleType_XiyouBoss;
		}
		return true;
	}

	public static bool _0024eVb()
	{
		int p;
		return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_RegretSelect, out p);
	}

	public static EquipSeparatorType _0024EVb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		if (BattleStaticVar.mainBattle._0024HEC() == BattleType.BattleType_GMTest)
		{
			BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
			if (hostTeam != null)
			{
				if (hostTeam._0024ciA() == BattleCamp.Attack)
				{
					return EquipSeparatorType.EquipSeparatorType_PVPTestAttack;
				}
				if (hostTeam._0024ciA() == BattleCamp.Defend)
				{
					return EquipSeparatorType.EquipSeparatorType_PVPTestDefend;
				}
			}
		}
		IStaticActorPool staticPool = BattleStaticVar.StaticPool;
		if (staticPool == null)
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		if (!staticPool._0024sQd(out var p))
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		if (p == EquipSeparatorType.EquipSeparatorType_PeakArenaPVP && !GameStaticVar.gamePlayer._0024HWd(p))
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return p;
	}

	public static bool _0024fVb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		return BattleStaticVar.battleType == BattleType.BattleType_FaBaoChallenge;
	}

	public static BattleActorFaBao _0024FVb()
	{
		if (!_0024fVb())
		{
			return null;
		}
		foreach (BattleActorBase item in BattleStaticVar.hostTeam._0024yHA(p1: true))
		{
			if (item is BattleActorFaBao)
			{
				return (BattleActorFaBao)item;
			}
		}
		return null;
	}

	public static BattleActorChar _0024gVb()
	{
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024QVC())
		{
			BattleTeamType battleTeamType = item._0024BGC();
			if ((battleTeamType == BattleTeamType.TeamB || battleTeamType == BattleTeamType.TeamBNpc || battleTeamType == BattleTeamType.TeamC || battleTeamType == BattleTeamType.TeamCNpc) && item._0024Hi())
			{
				return item;
			}
		}
		return null;
	}

	public static bool _0024GVb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbyssReappear)
		{
			return false;
		}
		int p = GameStaticVar.gamePlayer._0024KKd(0);
		return ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p).LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless;
	}

	public static bool _0024hVb(BattleResultDataCollection p1 = null)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbysslChallengeNewHard)
		{
			return false;
		}
		if (p1 != null)
		{
			if (p1.GetIntParam("isFirstHalf", out var p2))
			{
				return p2 == 0;
			}
			return false;
		}
		return GameStaticVar.gamePlayer._0024QTd();
	}

	public static List<ConfigDataBattleAchievementInfo> _0024HVb(ConfigDataBattleSceneInfo p1, BattleType p2)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p2 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
			if (abyssChallengeRoundInfo == null)
			{
				return p1.BattleAchievementInfos;
			}
			if (abyssChallengeRoundInfo.SecondBattleSceneId == p1.ID)
			{
				return p1.BattleAchievementInfos;
			}
			List<ConfigDataBattleAchievementInfo> list = new List<ConfigDataBattleAchievementInfo>();
			int newHardFirstHalf = ConfigDataAbysslChallengeExtInfo.Default.NewHardFirstHalf;
			int firstHalfBattleGroupId = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(newHardFirstHalf).FirstHalfBattleGroupId;
			foreach (KeyValuePair<int, ConfigDataAbysslChallengeBattlePoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeBattlePoolInfo())
			{
				if (item.Value.GroupId != firstHalfBattleGroupId || item.Value.BattleSceneId != p1.ID)
				{
					continue;
				}
				int num = 0;
				foreach (int battleAchId in item.Value.BattleAchIds)
				{
					ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchId);
					if (configDataBattleAchievementInfo != null)
					{
						int value = 0;
						int valueSafely = item.Value.NewHardAchIds.GetValueSafely(num++, 0);
						if (abyssChallengeRoundInfo.AchievementRandomEffects.TryGetValue(valueSafely, out value))
						{
							configDataBattleAchievementInfo.NewHardAssistId = value;
						}
						list.Add(configDataBattleAchievementInfo);
					}
				}
				break;
			}
			return list;
		}
		return p1.BattleAchievementInfos;
	}

	public static bool _0024iVb(ActorSkillBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return SkillFuncTypeHelper._0024rEb(p1._0024lCA());
	}

	public static StaticActorSourceFromType _0024IVb(FormationStaticActor p1)
	{
		return _0024jVb(p1.m_staticActor);
	}

	public static StaticActorSourceFromType _0024jVb(StaticActor p1)
	{
		if (p1 == null)
		{
			return StaticActorSourceFromType.Character;
		}
		StaticActorSourceFromType staticActorSourceFromType = p1._0024qMD();
		if (staticActorSourceFromType == StaticActorSourceFromType.ESKongFu)
		{
			return StaticActorSourceFromType.ESCharacter;
		}
		return staticActorSourceFromType;
	}

	public static void _0024JVb(FormationStaticActor p1, List<FormationStaticActor> p2)
	{
		if (p2 == null || p1 == null)
		{
			return;
		}
		StaticActorSourceFromType staticActorSourceFromType = _0024IVb(p1);
		bool flag = GodDemonUIUtil.IsGodDemon(p1.CharacterId);
		StringBuilder stringBuilder = new StringBuilder();
		string arg = string.Empty;
		bool flag2 = false;
		if (flag)
		{
			arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharacterId).Name;
			IEnumerable<int> source = p1.m_staticActor._0024XjC();
			for (int i = 0; i < p2.Count; i++)
			{
				FormationStaticActor formationStaticActor = p2.get_Item(i);
				if (staticActorSourceFromType == _0024IVb(formationStaticActor) && source.Contains(formationStaticActor.CharacterId))
				{
					flag2 = true;
					if (stringBuilder.Length > 0 && i < p2.Count - 1)
					{
						stringBuilder.Append('、');
					}
					stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(formationStaticActor.CharacterId).Name);
				}
			}
		}
		else
		{
			foreach (FormationStaticActor item in p2)
			{
				if (GodDemonUIUtil.IsGodDemon(item.CharacterId) && staticActorSourceFromType == _0024IVb(item) && item.m_staticActor._0024XjC().Contains(p1.CharacterId))
				{
					flag2 = true;
					arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.CharacterId).Name;
					stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharacterId).Name);
				}
			}
		}
		if (flag2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), stringBuilder.ToString(), arg), TipWindowUITask.TipType.Loop);
		}
		if (flag && (!GodDemonUIUtil.IsSlotFull(p1.m_staticActor, p2: true) || !GodDemonUIUtil.IsSlotFull(p1.m_staticActor, p2: false)))
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonNotFull.GetString(), p1.m_staticActor._0024Qmd().Name), TipWindowUITask.TipType.Loop);
		}
	}

	public static bool _0024kVb(List<FormationStaticActor> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (FormationStaticActor item in p1)
		{
			bool flag = GodDemonUIUtil.IsGodDemon(item.CharacterId);
			foreach (FormationStaticActor item2 in p1)
			{
				if (item2 != item && _0024IVb(item2) == _0024IVb(item))
				{
					bool flag2 = GodDemonUIUtil.IsGodDemon(item2.CharacterId);
					IEnumerable<int> enumerable;
					if (flag)
					{
						enumerable = item.m_staticActor._0024XjC();
					}
					else
					{
						enumerable = (flag2 ? item2.m_staticActor._0024XjC() : null);
					}
					if (enumerable != null && (enumerable.Contains(item.CharacterId) || enumerable.Contains(item2.CharacterId)))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool _0024KVb(List<FormationStaticActor> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (FormationStaticActor item in p1)
		{
			if (GodDemonUIUtil.IsGodDemon(item.CharacterId) && (!GodDemonUIUtil.IsSlotFull(item.m_staticActor, p2: true) || !GodDemonUIUtil.IsSlotFull(item.m_staticActor, p2: false)))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024lVb()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!gamePlayer._0024dVD(GameFunctionType.GameFunctionType_OneClickWin, out var _))
		{
			return false;
		}
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_Rift:
			return gamePlayer._0024uAD();
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			return gamePlayer._0024uED();
		default:
			return false;
		}
	}

	public static int _0024LVb(ConfigDataFaBaoSkillInfo p1, ConfigDataSkillInfo p2, FaBaoCustomizeType p3)
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (mainBattle != null)
		{
			int num = mainBattle._0024OvC(BattleStaticVar.hostTeamControllerId, p3);
			if (num > 0)
			{
				return num;
			}
		}
		return p3 switch
		{
			FaBaoCustomizeType.SkillConsume => p1?.SkillEnergyCost ?? 0, 
			FaBaoCustomizeType.CoolDown => p2?.SkillCD ?? 0, 
			FaBaoCustomizeType.TurnRecover => 0, 
			_ => 0, 
		};
	}

	public static bool _0024mVb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		if (BattleStaticVar.battleType != BattleType.BattleType_BossChallenge)
		{
			return false;
		}
		int p = GameStaticVar.gamePlayer._0024KKd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p);
		if (configDataBossChallengeLevelInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId)?.IsChineseStyle() ?? false;
	}
}
