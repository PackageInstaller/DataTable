using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class WaitPreBattleProcessClip : ProcessClip
{
	public int attackerId;

	public int hitterId;

	public int skillId;

	public SkillProcessAdapter skillAdapter;

	public bool isBreak;

	private SceneActorBase m_attacker;

	private SceneActorBase m_hitter;

	private float m_curDistance;

	private DramaTimeline m_dramaTimeline;

	private float m_maxDistance;

	private List<ProcessType> m_exceptTypeList = new List<ProcessType> { ProcessType.ProcessType_CooperateAttack };

	public override bool canStart
	{
		get
		{
			if (!isInstant)
			{
				return !isBreak;
			}
			return false;
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		m_attacker = null;
		m_hitter = null;
		m_dramaTimeline = null;
	}

	protected override void OnStartClip()
	{
		m_attacker = BattleSceneActorManager.Instance.GetSceneActor(attackerId);
		m_hitter = BattleSceneActorManager.Instance.GetSceneActor(hitterId);
		if (m_attacker == null || m_hitter == null)
		{
			Debug.LogError("没有找到攻击者或者受击者！！");
			End();
			return;
		}
		m_maxDistance = GetMaxDistance();
		m_maxDistance += m_hitter.BattleActorInfo.CharacterShowInfo.ExtraTargetDistance;
		m_maxDistance += m_attacker.BattleActorInfo.CharacterShowInfo.ExtraTargetDistance;
		m_curDistance = Vector3.Distance(m_attacker.transform.position, m_hitter.transform.position);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = m_attacker.DramaContainer._0024VUb(ConstDefine.m_announceAnimationClipName);
		SetActorEnterCombatTrigger(attackerId);
		SetActorEnterCombatTrigger(hitterId);
		if (dramaSequenceAnimationWrap == null)
		{
			Debug.LogError("找不到Drama： " + ConstDefine.m_announceAnimationClipName);
			End();
		}
		else
		{
			Play(dramaSequenceAnimationWrap);
		}
	}

	private float GetMaxDistance()
	{
		WrapProcessAdapter wrapProcessAdapter = skillAdapter.FindChildWrapAdapter(ProcessType.ProcessType_AttackBegin);
		if (wrapProcessAdapter != null && wrapProcessAdapter.FindChildBlockAdapter<ActionProcessAttackBase>(m_exceptTypeList) is AttackBaseProcessAdapter { characterMotion: not null } attackBaseProcessAdapter)
		{
			return attackBaseProcessAdapter.characterMotion.SuitDistance;
		}
		bool flag = ConfigDataLoader.Instance.CheckSkillIsRange(skillId);
		Grid2D grid2D = Grid2D._0024KFb(m_attacker.BattleActorInfo.RawLocation, m_hitter.BattleActorInfo.RawLocation);
		grid2D = new Grid2D(Mathf.Abs(grid2D.m_x), Mathf.Abs(grid2D.m_y));
		bool flag2 = Mathf.Abs(grid2D.m_x) + Mathf.Abs(grid2D.m_y) == 1;
		float nearRangeDistance = NormalActDelayContainer.Instance.m_nearRangeDistance;
		float farRangeDistance = NormalActDelayContainer.Instance.m_farRangeDistance;
		if (!flag)
		{
			return flag2 ? 3 : 5;
		}
		if (!flag2)
		{
			return farRangeDistance;
		}
		return nearRangeDistance;
	}

	private void Play(DramaSequenceAnimationWrap p1)
	{
		bool needReserve = !m_hitter.canPushBack;
		if (needReserve)
		{
			SceneActorBase hitter = m_hitter;
			m_hitter = m_attacker;
			m_attacker = hitter;
		}
		if (!m_hitter.canPushBack || !m_attacker.canPushBack)
		{
			m_attacker.transform.forward = m_attacker.BattleActorInfo.Dir;
			m_hitter.transform.forward = -m_attacker.transform.forward;
			m_hitter.transform.position = m_attacker.transform.position + m_attacker.transform.forward * m_curDistance;
		}
		if (!CheckActorOverrideSceneObj(attackerId) && !CheckActorOverrideSceneObj(hitterId))
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.Battle_SetAllSceneObjActive, p2: false);
		}
		m_hitter.UpdateActorPhysicalDir(m_attacker.transform.position - m_hitter.transform.position);
		m_attacker.UpdateActorPhysicalDir(m_hitter.transform.position - m_attacker.transform.position);
		m_dramaTimeline = p1.Register(m_attacker.gameObject);
		foreach (DramaPlayEfx item in m_dramaTimeline.FindDramas<DramaPlayEfx>())
		{
			if (item.Tag == "PlayAnnounceEfx")
			{
				item.Set("efxId", ConfigDataLoader.Instance.GetConfigDataConfigableConst(11).Value);
				item.AddActorId(attackerId);
				item.ParseData();
			}
			else if (item.Tag == "PlayDustEfx")
			{
				item.Set("efxId", ConfigDataLoader.Instance.GetConfigDataConfigableConst(12).Value);
				item.AddActorId(hitterId);
				item.ParseData();
			}
			item.isScenePerformance = false;
		}
		foreach (DramaPlayAnimation item2 in m_dramaTimeline.FindDramas<DramaPlayAnimation>())
		{
			item2.path = ConstDefine.m_dummyStateName;
			item2.blendIdleTrigger = true;
			if (item2.Tag == "PlayAnnounceAni")
			{
				item2.actor = m_attacker;
				item2.replaceName = ConstDefine.m_combatAnnounceClipName;
			}
			else if (item2.Tag == "OnRepelTrigger")
			{
				item2.actor = m_hitter;
				item2.xzRatioRootMotion = m_maxDistance - m_curDistance;
				if (item2.xzRatioRootMotion < 0f)
				{
					item2.xzRatioRootMotion = Mathf.Max(0f - m_maxDistance, item2.xzRatioRootMotion);
				}
				if (((BattleSceneActor)m_hitter).IsStun)
				{
					item2.isMute = true;
					((BattleSceneActor)m_hitter).Move(-m_hitter.transform.forward * (m_maxDistance - m_curDistance), BattlePipelineTimeSetting.Instance.m_stunHitterRepelBackTime);
				}
				else
				{
					item2.replaceName = ConstDefine.m_combatTakeAttackClipName;
				}
			}
		}
		bool flag = false;
		foreach (DramaCallFunction item3 in m_dramaTimeline.FindDramas<DramaCallFunction>())
		{
			if (item3.Tag == "Switch2BattleScene")
			{
				item3.SetAction(ModifyScenePositionAndRotation);
			}
			else if (item3.Tag == "OnEnd")
			{
				flag = true;
				Action<Dictionary<string, object>> action = (Dictionary<string, object> dictionary) =>
				{
					WarmUpResource();
					End();
				};
				item3.SetAction(action);
			}
			else if (item3.Tag == "Switch2BattleCamera")
			{
				Action<Dictionary<string, object>> action2 = (Dictionary<string, object> dictionary) =>
				{
					if (needReserve)
					{
						MonoSingleton<BattleSceneCameraManager>.Instance.Switch2BattleCamera((BattleSceneActor)m_hitter, (BattleSceneActor)m_attacker);
					}
					else
					{
						MonoSingleton<BattleSceneCameraManager>.Instance.Switch2BattleCamera((BattleSceneActor)m_attacker, (BattleSceneActor)m_hitter);
					}
				};
				item3.SetAction(action2);
			}
			else if (item3.Tag == "HideUnrelatedActor")
			{
				Action<Dictionary<string, object>> action3 = (Dictionary<string, object> dictionary) =>
				{
					List<int> p2 = new List<int> { attackerId, hitterId };
					BattleSceneActorManager.Instance.HideBattleSceneActorExcept(p2);
				};
				item3.SetAction(action3);
			}
		}
		if (flag)
		{
			m_dramaTimeline.Start();
		}
		else
		{
			m_dramaTimeline.Start(End);
		}
	}

	private void ModifyScenePositionAndRotation(Dictionary<string, object> p1)
	{
		CombatOverridePosition combatOverridePosition = Singleton<BattleSceneManager>.Instance.GetCombatOverridePosition();
		if (combatOverridePosition != null && (combatOverridePosition.IsNeedOverridePosition(m_attacker.ActorId) || combatOverridePosition.IsNeedOverridePosition(m_hitter.ActorId)))
		{
			if (combatOverridePosition.IsNeedOverridePosition(m_attacker.ActorId))
			{
				OverridePosition overridePosition = combatOverridePosition.GetOverridePosition(m_attacker.ActorId);
				Vector3 position = m_attacker.transform.position;
				Vector3 p2 = position - overridePosition.m_offsetPos;
				Vector3 vector = m_hitter.transform.position - m_attacker.transform.position;
				float num = Mathf.Atan2(vector.z, vector.x) * 57.29578f;
				float num2 = Mathf.Atan2(overridePosition.Dir.z, overridePosition.Dir.x) * 57.29578f;
				Singleton<BattleSceneManager>.Instance.UpdateCombatSceneOffset(p2, position, num2 - num);
			}
			else if (combatOverridePosition.IsNeedOverridePosition(m_hitter.ActorId))
			{
				OverridePosition overridePosition2 = combatOverridePosition.GetOverridePosition(m_hitter.ActorId);
				Vector3 position2 = m_hitter.transform.position;
				Vector3 p3 = position2 - overridePosition2.m_offsetPos;
				Vector3 vector2 = m_attacker.transform.position - m_hitter.transform.position;
				float num3 = Mathf.Atan2(vector2.z, vector2.x) * 57.29578f;
				float num4 = Mathf.Atan2(overridePosition2.Dir.z, overridePosition2.Dir.x) * 57.29578f;
				Singleton<BattleSceneManager>.Instance.UpdateCombatSceneOffset(p3, position2, num4 - num3);
			}
			m_hitter.SceneActorMaterialHandle.IsStone = false;
			m_hitter.ResetAnimatorSpeed(EActorAnimSpeedPriority.Stone);
			Singleton<BattleSceneManager>.Instance.ToggleScene(MapType.E_BATTLE);
			BattleSceneActorManager.Instance.SetActorsBattlePosition((BattleSceneActor)m_attacker, (BattleSceneActor)m_hitter);
		}
		else
		{
			Vector3 battleGridOffsetValue = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetBattleGridOffsetValue(m_attacker.BattleActorInfo.RawLocation);
			Vector3 position3 = m_attacker.transform.position;
			Vector3 p4 = m_hitter.transform.position - m_attacker.transform.position;
			float bestBattleDir = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetBestBattleDir(p4);
			Singleton<BattleSceneManager>.Instance.UpdateCombatSceneOffset(position3 - battleGridOffsetValue, position3, bestBattleDir);
			m_hitter.SceneActorMaterialHandle.IsStone = false;
			m_hitter.ResetAnimatorSpeed(EActorAnimSpeedPriority.Stone);
			Singleton<BattleSceneManager>.Instance.ToggleScene(MapType.E_BATTLE);
			BattleSceneActorManager.Instance.SetActorsBattlePosition((BattleSceneActor)m_attacker, (BattleSceneActor)m_hitter);
		}
	}

	private bool CheckActorOverrideSceneObj(int p1)
	{
		return BattleSceneActorManager.Instance.GetSceneActor(p1) is BattleSceneActorOverride;
	}

	private void SetActorEnterCombatTrigger(int p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (sceneActor != null)
		{
			sceneActor.SetRootMotionEnable();
			sceneActor.SetAnimatorParam("IsInCombat", p2: true);
			sceneActor.SceneActorMaterialHandle.InFogState = SceneActorMaterialHandle.FogState.ImmediatelyOutFog;
		}
	}

	private void WarmUpResource()
	{
		if (skillAdapter == null || skillAdapter.mainAttackAdapter == null)
		{
			return;
		}
		DramaSequenceAnimationWrap dramaWrap = skillAdapter.mainAttackAdapter.dramaWrap;
		if (!(dramaWrap != null))
		{
			return;
		}
		foreach (DramaSequenceAnimationWrap.DramaParam dramaParamInfo in dramaWrap.GetDramaParamInfos(DramaBase.E_DramaType.E_DramaPlayUnityTimeline))
		{
			if (dramaParamInfo.m_dramaParamsDict.ContainsKey("TimelineId"))
			{
				int intValue = ((Dictionary<string, DramaSequenceAnimationWrap.SerializeType>)dramaParamInfo.m_dramaParamsDict).get_Item("TimelineId").m_intValue;
				ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(intValue);
				if (configDataTimeLineInfo != null)
				{
					ResourceManager.Instance.LoadAssetSync<GameObject>(configDataTimeLineInfo.ResPath);
				}
			}
		}
	}
}
