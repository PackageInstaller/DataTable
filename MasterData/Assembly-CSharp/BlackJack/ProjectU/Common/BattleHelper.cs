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
	private static readonly List<int> _0024ZBb = new List<int> { 14, 30, 27, 80, 98, 100 };

	public static IEnumerable<int> otherProcessTypeIter => _0024ZBb;

	public static bool _0024uub(this BattleTeamBase _1)
	{
		if (_1 is BattleTeamPlayer battleTeamPlayer)
		{
			return battleTeamPlayer._0024JIA();
		}
		return true;
	}

	public static bool _0024Uub(this BattleTeamBase _1)
	{
		if (TeamUtility.IsFriendTeamType(_1._0024hHA()))
		{
			return true;
		}
		return false;
	}

	public static bool _0024vub(this ActorSkillBase _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC()).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
	}

	public static bool _0024Vub(this ConfigDataBattleSceneInfo _1)
	{
		return _1?.AllProbablySceneActionInfos.Exists((ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo) => configDataBattleSceneActionInfo.ActionType == BattleSceneActionType.BattleSceneActionType_CloseLoadingUI) ?? false;
	}

	public static IEnumerable<int> _0024wub(this ConfigDataBattleSceneInfo _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (_1.PreBattleSceneId != 0)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.PreBattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int item2 in configDataBattleSceneInfo._0024wub())
				{
					hashSet.Add(item2);
				}
			}
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in _1.CharActorSetups)
		{
			hashSet.Add(charActorSetup.CharacterId);
		}
		foreach (ConfigDataBattleSceneActionInfo allProbablySceneActionInfo in _1.AllProbablySceneActionInfos)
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
		if (_1.PostBattleSceneId != 0)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.PostBattleSceneId);
			if (configDataBattleSceneInfo2 != null)
			{
				foreach (int item4 in configDataBattleSceneInfo2._0024wub())
				{
					hashSet.Add(item4);
				}
			}
		}
		return hashSet;
	}

	public static bool _0024Wub(int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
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

	public static ProcessClip _0024xub(SceneActorBase _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (!_0024Wub(_1))
		{
			return null;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(configDataActorBufInfo.TriggerBehaviorId);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024oub(configDataDramaBehavior.Animation);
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
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(_1);
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = _1;
			dramaPlayAnimation.blendIdleTrigger = true;
		}
		List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
		for (int i = 0; i < list.Count; i++)
		{
			if (i < configDataDramaBehavior.CastEffect.Count)
			{
				DramaPlayEfx dramaPlayEfx = list.get_Item(i);
				dramaPlayEfx.Set("efxId", configDataDramaBehavior.CastEffect.get_Item(i));
				dramaPlayEfx.Set("addActorContainer", _1: true);
				dramaPlayEfx.AddActorId(_1.ActorId);
				dramaPlayEfx.SetOwnerActorId(_1.ActorId);
				dramaPlayEfx.ParseData();
			}
		}
		DramaSkillPullScreen dramaSkillPullScreen = dramaTimeline.FindDrama<DramaSkillPullScreen>();
		if (dramaSkillPullScreen != null)
		{
			dramaSkillPullScreen.Set("buffId", _1);
			dramaSkillPullScreen.Set("characterId", _1.CharacterId);
			dramaSkillPullScreen.Set("actorId", _1.ActorId);
			dramaSkillPullScreen.Set("processType", ProcessType.ProcessType_None);
			dramaSkillPullScreen.ParseData();
		}
		return WaitDramaTimelineProcessClip.Create(dramaTimeline);
	}

	public static DramaTimeline _0024Xub(SceneActorBase _1, string _1, IList<int> _1, bool _1, ProcessType _1)
	{
		return _0024yub(_1, _1, _1, _1, EAnnounceType.None, 0, 0, _1: false, _1, null);
	}

	public static DramaTimeline _0024yub(SceneActorBase _1, string _1, IList<int> _1, bool _1, EAnnounceType _1, int _1, int _1, bool _1, ProcessType _1, Action _1)
	{
		DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		if (!string.IsNullOrEmpty(_1))
		{
			DramaSequence dramaSequence = new DramaSequence();
			DramaPlayAnimation dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			dramaPlayAnimation.actor = _1;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaPlayAnimation.replaceName = _1;
			dramaPlayAnimation.blendIdleTrigger = true;
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				DramaSequence dramaSequence2 = new DramaSequence();
				DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence2.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				dramaPlayEfx.Set("efxId", _1.get_Item(i));
				dramaPlayEfx.Set("addActorContainer", _1: true);
				dramaPlayEfx.AddActorId(_1.ActorId);
				dramaPlayEfx.ParseData();
				dramaTimeline.AddDramaSequence(dramaSequence2);
			}
		}
		if (_1)
		{
			DramaSequence dramaSequence3 = new DramaSequence();
			((DramaCallFunction)dramaSequence3.CreateDrama(DramaBase.E_DramaType.E_CallFunction)).SetAction(delegate
			{
				Singleton<BattleSceneManager>.Instance.EnableSceneOverlay(0.45f, 0.2f, 0.9f, 0.2f);
			});
			dramaTimeline.AddDramaSequence(dramaSequence3);
		}
		if (_1 != EAnnounceType.None)
		{
			DramaSequence dramaSequence4 = new DramaSequence();
			DramaCallFunction dramaCallFunction = (DramaCallFunction)dramaSequence4.CreateDrama(DramaBase.E_DramaType.E_CallFunction);
			DramaBreak breakDrama = (DramaBreak)dramaSequence4.CreateDrama(DramaBase.E_DramaType.E_DramaBreak);
			if (dramaCallFunction != null && breakDrama != null)
			{
				breakDrama.Set("breakTimeline", _1: true);
				breakDrama.ParseData();
				dramaCallFunction.SetAction(delegate
				{
					if (_1)
					{
						BattlePerformUITask.Instance.PullSkillScreen(_1.BattleActorInfo.ActorId, _1, _1, _1, () =>
						{
							if (_1 != null)
							{
								_1();
							}
							breakDrama.Continue();
						});
					}
					else if ((_1 == EAnnounceType.SkillChange || _1 == EAnnounceType.PassiveSkillChange) && _1 <= 0)
					{
						_1?.Invoke();
						breakDrama.Continue();
					}
					else
					{
						BattlePerformUITask.Instance.ShowAnnounce(_1.ActorId, _1, _1, _1, () =>
						{
							_1?.Invoke();
							breakDrama.Continue();
						});
					}
				});
			}
			dramaTimeline.AddDramaSequence(dramaSequence4);
		}
		return dramaTimeline;
	}

	public static ProcessType _0024Yub(NormalActDelayContainer.ActType _1)
	{
		return _1 switch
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

	public static int _0024zub(ConfigDataCharacterShowInfo _1, ConfigDataSkillInfo _1, ProcessType _1, ActionProcessAttackBase _1 = null)
	{
		if (_1 == null || _1 == null)
		{
			return -1;
		}
		ConfigDataSkillInfo configDataSkillInfo = _0024Zub(_1, _1.OwnerCharId);
		switch (_1)
		{
		case ProcessType.ProcessType_NormalAttack:
		case ProcessType.ProcessType_NormalAttackFast:
			return _0024aUb(configDataSkillInfo.NormalAttackBehaviorIds, _1);
		case ProcessType.ProcessType_NormalFightBack:
			return _0024aUb(configDataSkillInfo.FightBackBehaviorIds, _1);
		case ProcessType.ProcessType_NormalDoubleHit:
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			return _0024aUb(configDataSkillInfo.DoubleHitBehaviorIds, _1);
		case ProcessType.ProcessType_NormalChasingStrike:
			return _0024aUb(configDataSkillInfo.ChasingStrikeBehaviorIds, _1);
		case ProcessType.ProcessType_CastSkill:
			return _0024aUb(configDataSkillInfo.CastSkillBehaviorIds, _1);
		case ProcessType.ProcessType_CooperateAttack:
		{
			if (_1 is ActionProcessCooperateProcess { m_processSkillId: not 0 } actionProcessCooperateProcess)
			{
				return _0024aUb(ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(actionProcessCooperateProcess.m_processSkillId).DramaBehviorIds, null);
			}
			ConfigDataCooperateAttackPerformance configDataCooperateAttackPerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(_1.ID);
			if (configDataCooperateAttackPerformance != null)
			{
				return _0024aUb(configDataCooperateAttackPerformance.DramaBehviorIds, _1);
			}
			break;
		}
		}
		return -1;
	}

	public static ConfigDataSkillInfo _0024Zub(ConfigDataSkillInfo _1, int _1)
	{
		if (!ConfigDataLoader.Instance.IsSouShenWeaponSkill(_1.ID))
		{
			return _1;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId);
			if (configDataSkillInfo != null)
			{
				return configDataSkillInfo;
			}
		}
		return _1;
	}

	private static int _0024aUb(List<int> _1, ConfigDataCharacterShowInfo _1)
	{
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(item);
				if (configDataDramaBehavior != null && configDataDramaBehavior.CharacterShowIds.Contains(_1.ID))
				{
					return configDataDramaBehavior.ID;
				}
			}
		}
		if (_1.Count > 0)
		{
			return _1.get_Item(0);
		}
		return -1;
	}

	public static void _0024AUb(DramaPlayEfx _1, int _1)
	{
		if (_1 < 0)
		{
			_1.Set("efxId", ConstDefine.m_commonHitEfx);
		}
		else
		{
			_1.Set("efxId", _1);
		}
	}

	public static int _0024bUb(this ActorSkillBase _1)
	{
		return (int)(long)_1._0024KdA() / 10;
	}

	public static int _0024BUb(this IStaticActor _1)
	{
		return (int)(long)_1._0024VfC() / 10;
	}

	public static void _0024cUb(ActionProcessSummon _1, int _1, bool _1, Action _1, bool _1 = false)
	{
		if (_1 && (!(_1.m_actor is BattleActorFacilitie) || BattleSceneActorManager.Instance.GetSceneActor(_1.m_actor._0024AFC()) != null))
		{
			return;
		}
		if (_1.m_actor is BattleActorWeatherBuf || _1.m_actor is BattleActorEnclosureBuf)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		int actorId = _1.m_actor._0024AFC();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor((_1.m_owner != null) ? _1.m_owner._0024AFC() : 0);
		int num = 0;
		if (actor != null)
		{
			num = _0024OUb(_1.m_actor._0024QFC(), actor.CharacterShowId);
		}
		BattleActorInfo battleActorInfo = BattleActorInfoManager.Instance.UpdateBattleActorInfo((BattleActorChar)_1.m_actor, num);
		if (battleActorInfo == null)
		{
			Debug.LogError("初始化ActorInfo失败， ActorId: " + _1.m_actor._0024AFC());
			_1();
			return;
		}
		if (_1.m_fixedDir.HasValue)
		{
			Grid2D value = _1.m_fixedDir.Value;
			battleActorInfo.Dir = new Vector3(value.m_x, 0f, value.m_y).normalized;
		}
		else if (_1.m_faced.HasValue)
		{
			Grid2D grid2D = Grid2D._0024Efb(_1.m_faced.Value, battleActorInfo.RawLocation);
			battleActorInfo.Dir = new Vector3(grid2D.m_x, 0f, grid2D.m_y).normalized;
		}
		else if (_1.m_actor._0024kEC() && actor != null && actor.ActorId != battleActorInfo.ActorId)
		{
			battleActorInfo.Dir = actor.Dir;
		}
		else
		{
			switch (_1.m_actor._0024LFC())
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
			_1();
			return;
		}
		if (sceneActorBase == null)
		{
			sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(battleActorInfo, _1: false);
		}
		if (_1.m_actor is BattleActorFacilitie)
		{
			((BattleSceneFacilitie)sceneActorBase).SetPendingSummon(_1);
			if (!_1)
			{
				if (!_1)
				{
					_0024CUb(_1, sceneActorBase);
				}
				_1();
			}
			return;
		}
		if (_1.m_actor is BattleActorGroundBuf || _1.m_actor is BattleActorWeatherBuf || _1.m_actor is BattleActorEnclosureBuf)
		{
			_1();
			return;
		}
		if (_1)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.ShowSceneActorBlood, actorId);
			_1();
			return;
		}
		if (_1.m_rushStartLocation.HasValue)
		{
			sceneActorBase.SetActorPosition(_1.m_rushStartLocation.Value);
		}
		if (BattleStaticVar.isInCutSceneState || BattleStaticVar.isPerformanceBattle)
		{
			string storyIdle = sceneActorBase.BattleActorInfo.CharacterShowInfo.StoryIdle;
			if (!string.IsNullOrEmpty(storyIdle))
			{
				sceneActorBase.SetClipOverrideName(sceneActorBase.AnimCtrl.normalIdleClipName, EIdleOverridePriority.CutScene, storyIdle);
			}
		}
		DramaTimeline dramaTimeline = _0024dUb(_1, sceneActorBase, _1);
		if (dramaTimeline == null)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.ShowSceneActorBlood, actorId);
			_1();
			return;
		}
		dramaTimeline.Start(() =>
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.ShowSceneActorBlood, actorId);
			_1();
		});
	}

	private static void _0024CUb(ActionProcessSummon _1, SceneActorBase _1)
	{
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024oub("Summon");
		if (!(dramaSequenceAnimationWrap != null))
		{
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(_1);
		foreach (DramaPlayAnimation item in dramaTimeline.FindDramas<DramaPlayAnimation>())
		{
			if (item != null)
			{
				item.actor = _1;
				item.blendIdleTrigger = true;
			}
		}
		foreach (DramaPlayEfx item2 in dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			item2.AddActorId(_1.ActorId);
		}
		dramaTimeline.Start();
	}

	private static DramaTimeline _0024dUb(ActionProcessSummon _1, SceneActorBase _1, int _1)
	{
		DramaTimeline dramaTimeline = null;
		if (!_1.BattleActorInfo.IsVisible)
		{
			return null;
		}
		if (_1.m_fadeInEffectId.HasValue)
		{
			if (_1.m_fadeInEffectId.Value == 3)
			{
				DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024oub("Summon");
				if (dramaSequenceAnimationWrap != null)
				{
					dramaTimeline = dramaSequenceAnimationWrap.Register(_1);
				}
			}
			else if (_1.m_fadeInEffectId.Value == 4)
			{
				return null;
			}
		}
		else
		{
			DramaSequenceAnimationWrap dramaSequenceAnimationWrap2 = _1.DramaContainer._0024oub("Summon");
			if (dramaSequenceAnimationWrap2 != null)
			{
				dramaTimeline = dramaSequenceAnimationWrap2.Register(_1);
			}
		}
		if (dramaTimeline == null)
		{
			dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
			DramaSequence dramaSequence = new DramaSequence();
			dramaTimeline.AddDramaSequence(dramaSequence);
			DramaCallFunction dramaCallFunction = (DramaCallFunction)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_CallFunction);
			if (_1.m_fadeInEffectId == 1)
			{
				dramaCallFunction.SetAction(delegate
				{
					_1.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
					_1.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.GraduallyShow;
				});
			}
			else if (_1.m_fadeInEffectId == 2 || _1.m_fadeInEffectId.GetValueOrDefault() == 0)
			{
				DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				int num = ((_1 > 0) ? _1 : ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId));
				string text = _0024DUb(_1);
				if (!string.IsNullOrEmpty(text))
				{
					dramaPlayEfx.Set("efxPath", text);
				}
				dramaPlayEfx.Set("efxId", num);
				dramaPlayEfx.AddActorId(_1.ActorId);
				dramaPlayEfx.ParseData();
				dramaCallFunction.SetAction(delegate
				{
					_1.SceneActorMaterialHandle.IsSummon = true;
				});
			}
			else if (ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1.m_fadeInEffectId.GetValueOrDefault()) != null)
			{
				DramaPlayEfx dramaPlayEfx2 = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
				int valueOrDefault = _1.m_fadeInEffectId.GetValueOrDefault();
				string text2 = _0024DUb(_1);
				if (!string.IsNullOrEmpty(text2))
				{
					dramaPlayEfx2.Set("efxPath", text2);
				}
				dramaPlayEfx2.Set("efxId", valueOrDefault);
				dramaPlayEfx2.AddActorId(_1.ActorId);
				dramaPlayEfx2.ParseData();
				dramaCallFunction.SetAction(delegate
				{
					_1.SceneActorMaterialHandle.IsSummon = true;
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
				dramaPlayAnimation.actor = _1;
				dramaPlayAnimation.blendIdleTrigger = true;
			}
			List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
			string text3 = _0024DUb(_1);
			foreach (DramaPlayEfx item in list)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					item.Set("efxPath", text3);
				}
				item.AddActorId(_1.ActorId);
			}
		}
		return dramaTimeline;
	}

	private static string _0024DUb(SceneActorBase _1)
	{
		if (!BattleCardGameHelper.IsCardGame() || _1.BattleActorInfo == null)
		{
			return string.Empty;
		}
		if (!(_1.BattleActorInfo.BattleActor is BattleActorSouShenCharacterBase))
		{
			return string.Empty;
		}
		bool flag = _1.BattleActorInfo.ControllerId == BattleStaticVar.hostTeamControllerId;
		_1.SetActiveSafely(_1: false);
		Singleton<TimerManager>.Instance.Start(1.27f, () =>
		{
			_1.SetActiveSafely(_1: true);
		});
		if (!flag)
		{
			return ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_CallCard_Hong);
		}
		return ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_CallCard_Lan);
	}

	public static int _0024eUb(BattleType _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(GameStaticVar.gamePlayer._0024IJd(1))?.EnergyFail ?? 0;
		case BattleType.BattleType_SecretsCreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(GameStaticVar.gamePlayer._0024IJd(0));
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
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(GameStaticVar.gamePlayer._0024IJd(0));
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
			return ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(GameStaticVar.gamePlayer._0024IJd(0))?.EnergyFail ?? 0;
		case BattleType.BattleType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(GameStaticVar.gamePlayer._0024IJd(0));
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
			return ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(GameStaticVar.gamePlayer._0024IJd(0))?.EnergyFail ?? 0;
		case BattleType.BattleType_OldRegion:
		case BattleType.BattleType_OldRegionTeam:
		{
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(GameStaticVar.gamePlayer._0024IJd(0));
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

	public static int _0024EUb(ActorSign _1, ActorSign _1)
	{
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(_1, _1);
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

	public static int _0024fUb(ActorSkillBase _1, BattleActorChar _1, ActorSign? _1 = null)
	{
		if (_1 == null)
		{
			return 0;
		}
		Fix64 fix = _1._0024uCA(_1, _1);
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

	public static void _0024FUb(int _1, Grid2D _1, bool _1 = true)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor != null && Grid2D._0024Bfb(sceneActor.BattleActorInfo.RawLocation, _1))
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(16);
			if (_1)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataConfigableConst.Value,
					ActorId = sceneActor.ActorId,
					Offset = Vector3.zero
				});
			}
			Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(null);
			sceneActor.SetActorPosition(_1, _1: true);
			sceneActor.BattleActorInfo._0024Ntb(_1);
			sceneActor.BattleActorInfo._0024otb();
			sceneActor.UpdateActorPhysicalDir(sceneActor.BattleActorInfo.Dir);
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(_1);
		}
		BattleSceneActor battleSceneActor = sceneActor as BattleSceneActor;
		if (battleSceneActor != null && battleSceneActor.IsGuardIdle && sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null)
		{
			Grid2D? grid2D = sceneActor.BattleActorInfo.BattleActor._0024xi();
			if (grid2D.HasValue)
			{
				battleSceneActor.LookAtGrid2D(Grid2D._0024efb(sceneActor.BattleActorInfo.Location, grid2D.Value));
			}
		}
	}

	public static bool _0024gUb(ConfigDataActorBufInfo _1, FightLogicFlag _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.HasFightLogicFlag(_1))
		{
			return true;
		}
		if (_1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			for (int i = 0; i < _1.FuncParams.Count; i++)
			{
				if (_0024gUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.FuncParams.get_Item(i)), _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool _0024GUb(ConfigDataActorBufInfo _1, BufFuncType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.FuncType == _1)
		{
			return true;
		}
		if (_1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			for (int i = 0; i < _1.FuncParams.Count; i++)
			{
				if (_0024GUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.FuncParams.get_Item(i)), _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool _0024hUb(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_WayPointEvent || _1 == BattleType.BattleType_WayPointRandomEvent)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = _0024HUb(_1, _1);
			if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataWayPointEventInfo _0024HUb(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_WayPointEvent || _1 == BattleType.BattleType_WayPointRandomEvent)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = null;
			foreach (KeyValuePair<int, ConfigDataWayPointEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointEventInfo())
			{
				if (item.Value.FuncTypeParam == _1)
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

	public static ConfigDataUnrealSeaLevelInfo _0024iUb(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_UnrealSea)
		{
			ConfigDataUnrealSeaLevelInfo result = null;
			foreach (KeyValuePair<int, ConfigDataUnrealSeaLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaLevelInfo())
			{
				if (item.Value.BattleSceneId == _1)
				{
					result = item.Value;
					break;
				}
			}
			return result;
		}
		return null;
	}

	public static bool _0024IUb()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024gdd();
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

	public static bool _0024jUb()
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

	public static bool _0024JUb()
	{
		if (PlayerPrefs.GetInt("BattleDanmuState", 1) == 1)
		{
			return true;
		}
		return false;
	}

	public static void _0024kUb(bool _1)
	{
		PlayerPrefs.SetInt("BattleDanmuState", _1 ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static bool _0024KUb()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024gdd();
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataStrategyInfo(configDataBattleSceneInfo.Strategy)?.IsUseSystemDanmu ?? false;
	}

	public static List<DanmakuEntry> _0024lUb(ConfigDataBattleSceneInfo _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ConfigDataStrategyInfo configDataStrategyInfo = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(_1.Strategy);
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
			else if (num == _1)
			{
				ConfigDataDanmuInfo configDataDanmuInfo = ConfigDataLoader.Instance.GetConfigDataDanmuInfo(danmu);
				if (configDataDanmuInfo != null)
				{
					list.Add(new DanmakuEntry
					{
						Content = ConfigDataUtils._0024MGb(configDataDanmuInfo.DescStrKey)
					});
				}
			}
		}
		return list;
	}

	public static bool _0024LUb()
	{
		if (_0024MUb())
		{
			return false;
		}
		return BattleStaticVar.battleSceneConfig?.CanAutoContinue ?? false;
	}

	public static int _0024mUb()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_battleTurnCount;
				}
			}
		}
		return 0;
	}

	public static bool _0024MUb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && !_0024NUb())
		{
			return _0024nUb();
		}
		return true;
	}

	public static bool _0024nUb()
	{
		return BattleStaticVar.battleType._0024Heb();
	}

	public static bool _0024NUb(bool _1 = true)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld)
		{
			if (_1)
			{
				return BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby;
			}
			return false;
		}
		return true;
	}

	public static bool _0024oUb()
	{
		bool result = false;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null && Singleton<BattleManager>.Instance.mainBattle._0024bdd() != null)
		{
			result = true;
		}
		return result;
	}

	public static int _0024OUb(int _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			for (int i = 0; i < configDataCharacterInfo.SummonOverrideShowIds.Count; i++)
			{
				if (_1 == configDataCharacterInfo.SummonOverrideShowIds.get_Item(i).SummonerShowId)
				{
					return configDataCharacterInfo.SummonOverrideShowIds.get_Item(i).CreatureShowId;
				}
			}
		}
		return 0;
	}

	public static bool _0024pUb()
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

	public static bool _0024PUb(ConfigDataBattleSceneInfo _1, BattleRecord _1)
	{
		if (_1.PostBattleSceneId > 0 && _1 != null)
		{
			return _1._0024bEb(BattleStaticVar.hostUserId);
		}
		return false;
	}

	public static bool _0024qUb(int _1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor != null)
		{
			if (!actor._0024yTb())
			{
				return actor.IsVisible;
			}
			return true;
		}
		return true;
	}

	public static bool _0024QUb(ProcessType _1)
	{
		return _0024ZBb.Contains((int)_1);
	}

	public static int _0024rUb()
	{
		int num = 0;
		if (GameStaticVar.gamePlayer != null && GameStaticVar.playerContext != null)
		{
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = GameStaticVar.gamePlayer._0024tAe();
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

	public static bool _0024RUb()
	{
		Debug.Log($"FriendHelperActiveCheck");
		return true;
	}

	public static bool _0024sUb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_YunShan)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_YunShanReview;
		}
		return true;
	}

	public static bool _0024SUb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_ArenaBattle && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby;
		}
		return true;
	}

	public static bool _0024tUb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_SelfBuildSect)
		{
			return BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect_DefenceTest;
		}
		return true;
	}

	public static bool _0024TUb()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_FengShen;
	}

	public static bool _0024uUb()
	{
		return BattleStaticVar.battleType == BattleType.BattleType_GDTribulation;
	}

	public static bool _0024UUb(int _1)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_RelicBattle)
		{
			return false;
		}
		if (Singleton<BattleManager>.Instance.mainBattle is IRelicBattleEnv relicBattleEnv)
		{
			return relicBattleEnv._0024Zfd(_1);
		}
		return false;
	}

	public static CharacterDetailDataType _0024vUb()
	{
		if (_0024tUb())
		{
			return CharacterDetailDataType.SBSect;
		}
		if (_0024xUb() != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return CharacterDetailDataType.EquipSeparator;
		}
		return CharacterDetailDataType.Normal;
	}

	public static bool _0024VUb(ControllerId _1, int _1, Grid2D _1)
	{
		foreach (BattleGrid item in Singleton<BattleManager>.Instance.mainBattle._0024lzC(_1, _1))
		{
			if (Grid2D._0024bfb(new Grid2D(item._0024ueC(), item._0024UeC()), _1))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024wUb()
	{
		BattleType battleType = BattleStaticVar.battleType;
		if (battleType != BattleType.BattleType_XiyouStory && battleType != BattleType.BattleType_XiyouStoryBoss)
		{
			return battleType == BattleType.BattleType_XiyouBoss;
		}
		return true;
	}

	public static bool _0024WUb()
	{
		int ;
		return GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_RegretSelect, out );
	}

	public static EquipSeparatorType _0024xUb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		if (BattleStaticVar.mainBattle._0024MDC() == BattleType.BattleType_GMTest)
		{
			BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
			if (hostTeam != null)
			{
				if (hostTeam._0024NHA() == BattleCamp.Attack)
				{
					return EquipSeparatorType.EquipSeparatorType_PVPTestAttack;
				}
				if (hostTeam._0024NHA() == BattleCamp.Defend)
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
		if (!staticPool._0024qPd(out var ))
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		if ( == EquipSeparatorType.EquipSeparatorType_PeakArenaPVP && !GameStaticVar.gamePlayer._0024FVd())
		{
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return ;
	}

	public static bool _0024XUb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		return BattleStaticVar.battleType == BattleType.BattleType_FaBaoChallenge;
	}

	public static BattleActorFaBao _0024yUb()
	{
		if (!_0024XUb())
		{
			return null;
		}
		foreach (BattleActorBase item in BattleStaticVar.hostTeam._0024JHA(_1: true))
		{
			if (item is BattleActorFaBao)
			{
				return (BattleActorFaBao)item;
			}
		}
		return null;
	}

	public static BattleActorChar _0024YUb()
	{
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024qUC())
		{
			BattleTeamType battleTeamType = item._0024gFC();
			if ((battleTeamType == BattleTeamType.TeamB || battleTeamType == BattleTeamType.TeamBNpc || battleTeamType == BattleTeamType.TeamC || battleTeamType == BattleTeamType.TeamCNpc) && item._0024Hi())
			{
				return item;
			}
		}
		return null;
	}

	public static bool _0024zUb()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbyssReappear)
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024IJd(0);
		return ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(num).LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless;
	}

	public static bool _0024ZUb(BattleResultDataCollection _1 = null)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbysslChallengeNewHard)
		{
			return false;
		}
		if (_1 != null)
		{
			if (_1.GetIntParam("isFirstHalf", out var _2))
			{
				return _2 == 0;
			}
			return false;
		}
		return GameStaticVar.gamePlayer._0024OSd();
	}

	public static List<ConfigDataBattleAchievementInfo> _0024avb(ConfigDataBattleSceneInfo _1, BattleType _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024CgD();
			if (abyssChallengeRoundInfo == null)
			{
				return _1.BattleAchievementInfos;
			}
			if (abyssChallengeRoundInfo.SecondBattleSceneId == _1.ID)
			{
				return _1.BattleAchievementInfos;
			}
			List<ConfigDataBattleAchievementInfo> list = new List<ConfigDataBattleAchievementInfo>();
			int newHardFirstHalf = ConfigDataAbysslChallengeExtInfo.Default.NewHardFirstHalf;
			int firstHalfBattleGroupId = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(newHardFirstHalf).FirstHalfBattleGroupId;
			foreach (KeyValuePair<int, ConfigDataAbysslChallengeBattlePoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeBattlePoolInfo())
			{
				if (item.Value.GroupId != firstHalfBattleGroupId || item.Value.BattleSceneId != _1.ID)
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
		return _1.BattleAchievementInfos;
	}

	public static bool _0024Avb(ActorSkillBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return SkillFuncTypeHelper._0024Leb(_1._0024gCA());
	}

	public static StaticActorSourceFromType _0024bvb(FormationStaticActor _1)
	{
		return _0024Bvb(_1.m_staticActor);
	}

	public static StaticActorSourceFromType _0024Bvb(StaticActor _1)
	{
		if (_1 == null)
		{
			return StaticActorSourceFromType.Character;
		}
		StaticActorSourceFromType staticActorSourceFromType = _1._0024oLD();
		if (staticActorSourceFromType == StaticActorSourceFromType.ESKongFu)
		{
			return StaticActorSourceFromType.ESCharacter;
		}
		return staticActorSourceFromType;
	}

	public static void _0024cvb(FormationStaticActor _1, List<FormationStaticActor> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		StaticActorSourceFromType staticActorSourceFromType = _0024bvb(_1);
		bool flag = GodDemonUIUtil.IsGodDemon(_1.CharacterId);
		StringBuilder stringBuilder = new StringBuilder();
		string arg = string.Empty;
		bool flag2 = false;
		if (flag)
		{
			arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharacterId).Name;
			IEnumerable<int> source = _1.m_staticActor._0024BIC();
			for (int i = 0; i < _1.Count; i++)
			{
				FormationStaticActor formationStaticActor = _1.get_Item(i);
				if (staticActorSourceFromType == _0024bvb(formationStaticActor) && source.Contains(formationStaticActor.CharacterId))
				{
					flag2 = true;
					if (stringBuilder.Length > 0 && i < _1.Count - 1)
					{
						stringBuilder.Append('、');
					}
					stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(formationStaticActor.CharacterId).Name);
				}
			}
		}
		else
		{
			foreach (FormationStaticActor item in _1)
			{
				if (GodDemonUIUtil.IsGodDemon(item.CharacterId) && staticActorSourceFromType == _0024bvb(item) && item.m_staticActor._0024BIC().Contains(_1.CharacterId))
				{
					flag2 = true;
					arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.CharacterId).Name;
					stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharacterId).Name);
				}
			}
		}
		if (flag2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), stringBuilder.ToString(), arg), TipWindowUITask.TipType.Loop);
		}
		if (flag && (!GodDemonUIUtil.IsSlotFull(_1.m_staticActor, _1: true) || !GodDemonUIUtil.IsSlotFull(_1.m_staticActor, _1: false)))
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonNotFull.GetString(), _1.m_staticActor._0024Old().Name), TipWindowUITask.TipType.Loop);
		}
	}

	public static bool _0024Cvb(List<FormationStaticActor> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (FormationStaticActor item in _1)
		{
			bool flag = GodDemonUIUtil.IsGodDemon(item.CharacterId);
			foreach (FormationStaticActor item2 in _1)
			{
				if (item2 != item && _0024bvb(item2) == _0024bvb(item))
				{
					bool flag2 = GodDemonUIUtil.IsGodDemon(item2.CharacterId);
					IEnumerable<int> enumerable;
					if (flag)
					{
						enumerable = item.m_staticActor._0024BIC();
					}
					else
					{
						enumerable = (flag2 ? item2.m_staticActor._0024BIC() : null);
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

	public static bool _0024dvb(List<FormationStaticActor> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (FormationStaticActor item in _1)
		{
			if (GodDemonUIUtil.IsGodDemon(item.CharacterId) && (!GodDemonUIUtil.IsSlotFull(item.m_staticActor, _1: true) || !GodDemonUIUtil.IsSlotFull(item.m_staticActor, _1: false)))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024Dvb()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!gamePlayer._0024bUD(GameFunctionType.GameFunctionType_OneClickWin, out var _))
		{
			return false;
		}
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_Rift:
			return gamePlayer._0024sZd();
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			return gamePlayer._0024sDD();
		default:
			return false;
		}
	}

	public static int _0024evb(ConfigDataFaBaoSkillInfo _1, ConfigDataSkillInfo _1, FaBaoCustomizeType _1)
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (mainBattle != null)
		{
			int num = mainBattle._0024ouC(BattleStaticVar.hostTeamControllerId, _1);
			if (num > 0)
			{
				return num;
			}
		}
		return _1 switch
		{
			FaBaoCustomizeType.SkillConsume => _1?.SkillEnergyCost ?? 0, 
			FaBaoCustomizeType.CoolDown => _1?.SkillCD ?? 0, 
			FaBaoCustomizeType.TurnRecover => 0, 
			_ => 0, 
		};
	}

	public static bool _0024Evb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		if (BattleStaticVar.battleType != BattleType.BattleType_BossChallenge)
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024IJd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(num);
		if (configDataBossChallengeLevelInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId)?.IsChineseStyle() ?? false;
	}
}
