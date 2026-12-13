using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CastSkillProcessAdapter : AttackBaseProcessAdapter
{
	public CastSkillProcessAdapter originCastSkillAdapter;

	public int overrideCastBuffId;

	public int originCastSkillId;

	public bool isOriginCastSkill;

	public bool needFastPerformance;

	private int m_overrideCastShowId;

	public override bool isSkillPullScreen
	{
		get
		{
			if (overrideCastBuffId <= 0)
			{
				return m_overrideCastShowId <= 0;
			}
			return false;
		}
	}

	public override int pullScreenId
	{
		get
		{
			if (!isSkillPullScreen)
			{
				return overrideCastBuffId;
			}
			return base.pullScreenId;
		}
	}

	public override bool isFastPerformance
	{
		get
		{
			if (!needFastPerformance && !isOriginCastSkill)
			{
				return m_overrideCastShowId > 0;
			}
			return true;
		}
	}

	protected override bool CheckPerformance()
	{
		if (dramaWrap == null && (overrideCastBuffId > 0 || m_overrideCastShowId > 0))
		{
			if (overrideCastBuffId > 0)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(overrideCastBuffId);
				if (configDataActorBufInfo != null && configDataActorBufInfo.TriggerBehaviorId > 0)
				{
					Debug.LogError(string.Format("找不到Drama: {0}, BuffId: {1}, AttackType: {2}", (m_dramaBehavior != null) ? m_dramaBehavior.Animation : m_dramaBehaviourId.ToString(), overrideCastBuffId, "Buff"));
				}
				return false;
			}
			if (m_overrideCastShowId > 0)
			{
				Debug.LogError(string.Format("找不到Drama: {0}, ShowId: {1}, AttackType: {2}", (m_dramaBehavior != null) ? m_dramaBehavior.Animation : m_dramaBehaviourId.ToString(), m_overrideCastShowId, "OriginCast"));
				return false;
			}
		}
		if (base.CheckPerformance())
		{
			return !BattleStaticVar.isSkippingBattlePerformance;
		}
		return false;
	}

	protected override bool CheckInit()
	{
		if (m_attackProcess == null)
		{
			Debug.LogError("没有攻击的Process");
			return false;
		}
		if (m_skillInfo == null)
		{
			Debug.LogError("找不到技能：" + m_attackProcess.m_skillId);
			return false;
		}
		return true;
	}

	protected override ProcessClip OnGetPerformanceClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (skillAdapter == null)
		{
			sequenceProcessClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene, m_attackProcess.m_owner._0024AFC()));
			List<int> list = new List<int>();
			list.AddRange(m_attackProcess._0024LZA());
			sequenceProcessClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PassiveSwitch2CombatScene, list));
		}
		sequenceProcessClip.Add(AddCombatUIPerformProcessClip());
		int num = 0;
		if (m_attackProcess != null)
		{
			foreach (int item in m_attackProcess._0024LZA())
			{
				if (BattleHelper._0024qUb(item))
				{
					num++;
				}
			}
		}
		bool flag = m_attacker != null && !BattleHelper._0024qUb(m_attacker.ActorId);
		if ((!isScenePerformance && !needShowAnimation) || (flag && num == 0))
		{
			sequenceProcessClip.Add(GetOtherProcessClip());
			sequenceProcessClip.Add(GetEndProcessClip());
			return sequenceProcessClip;
		}
		if (flag && num > 0)
		{
			if (m_attacker != null)
			{
				CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
				cameraFocusPosProcessClip.lookAtTrans = m_attacker.transform;
				sequenceProcessClip.Add(cameraFocusPosProcessClip);
			}
			int num2 = 0;
			if (m_attackProcess != null)
			{
				num2 = m_attackProcess._0024LZA().First();
			}
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num2);
			if (sceneActor != null)
			{
				CameraFocusPosProcessClip cameraFocusPosProcessClip2 = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
				cameraFocusPosProcessClip2.lookAtTrans = sceneActor.transform;
				sequenceProcessClip.Add(cameraFocusPosProcessClip2);
			}
		}
		else if (m_attackProcess is ActionProcessTriggerBuffCastSkill && m_attacker != null)
		{
			CameraFocusPosProcessClip cameraFocusPosProcessClip3 = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
			cameraFocusPosProcessClip3.lookAtTrans = m_attacker.transform;
			sequenceProcessClip.Add(cameraFocusPosProcessClip3);
		}
		Grid2D  = default;
		if (m_attacker != null && m_attacker.canRotate && Singleton<BattlePredictManager>.Instance.CheckIsPredictSkill(m_attacker.ActorId, m_skillInfo.ID, ref ))
		{
			TurnDirProcessClip turnDirProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<TurnDirProcessClip>();
			turnDirProcessClip.actorId = m_attacker.ActorId;
			turnDirProcessClip.targetGrid = ;
			turnDirProcessClip.isImmediate = true;
			sequenceProcessClip.Add(turnDirProcessClip);
		}
		sequenceProcessClip.Add(m_dramaHandler.GetDramaTimelineProcessClip(out var _2));
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		if (!HasParentOf(ProcessType.ProcessType_SkillHead))
		{
			parallelProcessClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_timeOfSubSkillMinType));
		}
		parallelProcessClip.Add(sequenceProcessClip);
		parallelProcessClip.Add(GetLastDramaFinishClip(_2));
		return parallelProcessClip;
	}

	protected virtual ProcessClip AddCombatUIPerformProcessClip()
	{
		return CombatUIPerformProcessClip.Create(m_attackProcess, _1: false);
	}

	protected override ConfigDataDramaBehavior GetDramaBehavior()
	{
		if (overrideCastBuffId > 0)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(overrideCastBuffId);
			if (configDataActorBufInfo != null)
			{
				return ConfigDataLoader.Instance.GetConfigDataDramaBehavior(configDataActorBufInfo.TriggerBehaviorId);
			}
		}
		if (originCastSkillId > 0)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = null;
			if (m_attacker != null && m_attacker.BattleActorInfo != null)
			{
				configDataCharacterShowInfo = m_attacker.BattleActorInfo.CharacterShowInfo;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(originCastSkillId);
			if (configDataSkillInfo != null && configDataCharacterShowInfo != null)
			{
				int num = BattleHelper._0024zub(configDataCharacterShowInfo, configDataSkillInfo, m_attackProcess.Type);
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num);
				if (configDataDramaBehavior != null)
				{
					m_overrideCastShowId = configDataDramaBehavior.ExtraDramaBehaviorIds.GetValueSafely(0, 0);
					return ConfigDataLoader.Instance.GetConfigDataDramaBehavior(m_overrideCastShowId);
				}
			}
		}
		if (GetParentOf(ProcessType.ProcessType_SkillStageBegin) is SkillStageAdapter skillStageAdapter)
		{
			ConfigDataDramaBehavior skillStageDrama = SkillStageHelper.GetSkillStageDrama(skillStageAdapter.m_skillId, skillStageAdapter.m_skillStage);
			if (skillStageDrama != null)
			{
				m_dramaBehaviourId = skillStageDrama.ID;
				m_overrideCastShowId = skillStageDrama.ID;
				return skillStageDrama;
			}
		}
		return base.GetDramaBehavior();
	}

	protected override ProcessClip GetEndProcessClip()
	{
		if (skillAdapter == null)
		{
			List<int> list = new List<int>();
			list.Add(m_attackProcess.m_owner._0024AFC());
			list.AddRange(m_attackProcess._0024LZA());
			return SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene, list);
		}
		return base.GetEndProcessClip();
	}

	public override void OnRelease()
	{
		base.OnRelease();
		overrideCastBuffId = 0;
		originCastSkillId = 0;
		m_overrideCastShowId = 0;
		isOriginCastSkill = false;
		needFastPerformance = false;
		originCastSkillAdapter = null;
	}

	protected override void OnPrepareGetClip()
	{
		if (overrideCastBuffId > 0)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(overrideCastBuffId);
			if (configDataActorBufInfo != null && configDataActorBufInfo.HasFightLogicFlag(FightLogicFlag.FightLogicFlag_IsGuardAttack))
			{
				needFastPerformance = true;
			}
		}
		for (int i = 0; i < m_processList.Count; i++)
		{
			ActionProcess actionProcess = m_processList.get_Item(i);
			if (actionProcess.Type != ProcessType.ProcessType_Summon)
			{
				continue;
			}
			int num = actionProcess.m_owner._0024AFC();
			if (num <= 0)
			{
				continue;
			}
			int num2 = -1;
			for (int j = 0; j < m_processList.Count && j < i; j++)
			{
				if (m_processList.get_Item(j).m_owner != null && m_processList.get_Item(j).m_owner._0024AFC() == num)
				{
					num2 = j;
					break;
				}
			}
			if (num2 >= 0)
			{
				m_processList.RemoveAt(i);
				m_processList.Insert(num2, actionProcess);
			}
		}
		base.OnPrepareGetClip();
	}

	protected override ProcessClip GetOtherProcessClip()
	{
		ParallelProcessClip parallelProcessClip = base.GetOtherProcessClip() as ParallelProcessClip;
		bool flag = CheckPerformance();
		SkillStageAdapter skillStageAdapter = GetParentOf(ProcessType.ProcessType_SkillStageBegin) as SkillStageAdapter;
		if (flag || skillStageAdapter == null)
		{
			for (int i = 0; i < m_processList.Count; i++)
			{
				ActionProcess actionProcess = m_processList.get_Item(i);
				if (actionProcess.Type == ProcessType.ProcessType_Teleport && IsTriggerProcessMissingInCurrentBlock(actionProcess))
				{
					parallelProcessClip.Add(GetTriggeredProcessClip(actionProcess));
				}
			}
			return parallelProcessClip;
		}
		if (parallelProcessClip == null)
		{
			parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		}
		for (int j = 0; j < m_processList.Count; j++)
		{
			if (m_processList.get_Item(j).m_trigerByProcessId != 0)
			{
				parallelProcessClip.Add(GetTriggeredProcessClip(m_processList.get_Item(j)));
			}
		}
		return parallelProcessClip;
	}

	private bool IsTriggerProcessMissingInCurrentBlock(ActionProcess _1)
	{
		if (_1 == null || _1.m_trigerByProcessId == 0)
		{
			return false;
		}
		for (int i = 0; i < m_processList.Count; i++)
		{
			if (m_processList.get_Item(i).m_id == _1.m_trigerByProcessId)
			{
				return false;
			}
		}
		return true;
	}

	protected override ProcessClip GetPreEndClip()
	{
		if (!BattleStaticVar.isSkippingBattlePerformance)
		{
			return base.GetPreEndClip();
		}
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (ActionProcess process in m_processList)
		{
			if (process.Type == ProcessType.ProcessType_Teleport)
			{
				parallelProcessClip.Add(ActionProcessFactory.CreateProcessClip(process));
			}
		}
		return parallelProcessClip;
	}
}
