using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SkillPipelineProcessAdapter : WrapProcessAdapter
{
	private List<ProcessType> m_typeList = new List<ProcessType>
	{
		ProcessType.ProcessType_PassiveMove,
		ProcessType.ProcessType_Teleport
	};

	private ActionProcessSkillHead m_skillHeadProcss;

	private SkillProcessAdapter m_skillAdapter;

	private int m_skillAdapterIndex;

	private SequenceProcessClip m_sequenceClip;

	private bool m_hasOtherAttackInPreSkill;

	private static List<ActionProcess> m_tempProcessList = new List<ActionProcess>();

	public override ProcessType closeType => ProcessType.ProcessType_SkillPipelineEnd;

	public SkillProcessAdapter skillAdapter => m_skillAdapter;

	protected override void OnClose()
	{
		m_skillAdapter = FindChildWrapAdapter(ProcessType.ProcessType_SkillHead) as SkillProcessAdapter;
		m_skillHeadProcss = m_skillAdapter.openProcess as ActionProcessSkillHead;
		m_skillAdapterIndex = childList.IndexOf(m_skillAdapter);
		if (!m_skillAdapter.isFadeCamera && m_skillAdapter.skillInfo.DisableTransferPassiveMoveOrTeleportAfterCaskSkill == 0)
		{
			TransferLastProcess();
		}
	}

	protected override ProcessClip OnGetClip()
	{
		m_sequenceClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		m_hasOtherAttackInPreSkill = HasOtherAttackInPreSkill() || m_skillHeadProcss.m_isTriggerCooperateDefend;
		HandlePreSkill();
		HandleSkill();
		HandlePostSkill();
		return m_sequenceClip;
	}

	private void HandlePreSkill()
	{
		m_sequenceClip.Add(GetCameraFocusClip());
		m_sequenceClip.Add(GetFaceToFaceClip());
		m_sequenceClip.Add(GetCallbackClip(BroadCastCombatFlow));
		if (m_skillHeadProcss.m_isTriggerCooperateDefend)
		{
			m_sequenceClip.Add(GetProtectStartClip());
		}
		if (m_skillHeadProcss.m_owner._0024GFC()._0024uub())
		{
			m_sequenceClip.Add(GetSkillBloadCastProcess());
		}
		for (int i = 0; i < m_skillAdapterIndex; i++)
		{
			m_sequenceClip.Add(childList.get_Item(i).GetClip());
		}
		m_sequenceClip.Add(ExecuteDeadActorProcessClip.Create());
	}

	private void HandleSkill()
	{
		m_sequenceClip.Add(m_skillAdapter.GetClip());
		m_sequenceClip.Add(ExecuteDeadActorProcessClip.Create(_1: true));
	}

	private void TransferLastProcess()
	{
		BlockProcessAdapter blockProcessAdapter = m_skillAdapter.FindChildBlockAdapter<ActionProcessAttackBase>();
		if (blockProcessAdapter != null)
		{
			for (int i = m_skillAdapterIndex + 1; i < childList.Count; i++)
			{
				foreach (ProcessType type in m_typeList)
				{
					childList.get_Item(i).TransferActionProcessByProcessType(type, m_tempProcessList);
				}
			}
			blockProcessAdapter.AddProcess(m_tempProcessList);
		}
		m_tempProcessList.Clear();
	}

	private void HandlePostSkill()
	{
		if (m_skillHeadProcss.m_isTriggerCooperateDefend)
		{
			m_sequenceClip.Add(GetProtectEndClip());
		}
		m_sequenceClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_waitTimeBeforeFinish, _1: true));
		for (int i = m_skillAdapterIndex + 1; i < childList.Count; i++)
		{
			m_sequenceClip.Add(childList.get_Item(i).GetClip());
		}
		m_sequenceClip.Add(ExecuteDeadActorProcessClip.Create());
	}

	private ProcessClip GetSkillBloadCastProcess()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		CastSkillBroadcastProcessClip castSkillBroadcastProcessClip = null;
		castSkillBroadcastProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CastSkillBroadcastProcessClip>();
		castSkillBroadcastProcessClip.isBegin = true;
		castSkillBroadcastProcessClip.srcId = m_skillHeadProcss.m_owner._0024AFC();
		castSkillBroadcastProcessClip.destLocation = m_skillHeadProcss.m_destLocation;
		sequenceProcessClip.Add(castSkillBroadcastProcessClip);
		DelayProcessClip delayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DelayProcessClip>();
		delayProcessClip.delayTime = BattlePipelineTimeSetting.Instance.m_castSkillTime;
		sequenceProcessClip.Add(delayProcessClip);
		castSkillBroadcastProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CastSkillBroadcastProcessClip>();
		castSkillBroadcastProcessClip.isBegin = false;
		sequenceProcessClip.Add(castSkillBroadcastProcessClip);
		m_sequenceClip.Add(DelayProcessClip.Create(0f));
		return sequenceProcessClip;
	}

	private ProcessClip GetProtectStartClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		BackwardProcessClip backwardProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BackwardProcessClip>();
		backwardProcessClip.attackerId = m_skillHeadProcss.m_owner._0024AFC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_skillHeadProcss.m_destLocation, ActorType.Actor);
		backwardProcessClip.actorId = ((sceneActor != null) ? sceneActor.ActorId : 0);
		sequenceProcessClip.Add(backwardProcessClip);
		ProtectProcessClip protectProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ProtectProcessClip>();
		protectProcessClip.attackerId = m_skillHeadProcss.m_owner._0024AFC();
		protectProcessClip.protecterId = m_skillHeadProcss.m_cooperateDefenderId;
		protectProcessClip.targetGridPos = m_skillHeadProcss.m_destLocation;
		sequenceProcessClip.Add(protectProcessClip);
		SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(m_skillHeadProcss.m_cooperateDefenderId);
		sequenceProcessClip.Add(BattleHelper._0024xub(sceneActor2, m_skillHeadProcss.m_cooperateDefendBufId));
		return sequenceProcessClip;
	}

	private ProcessClip GetProtectEndClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		ProtectEndProcessClip protectEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ProtectEndProcessClip>();
		protectEndProcessClip.actorId = m_skillHeadProcss.m_cooperateDefenderId;
		sequenceProcessClip.Add(protectEndProcessClip);
		ForwardProcessClip forwardProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ForwardProcessClip>();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_skillHeadProcss.m_destLocation, ActorType.Actor);
		forwardProcessClip.actorId = ((sceneActor != null) ? sceneActor.ActorId : 0);
		forwardProcessClip.location = m_skillHeadProcss.m_destLocation;
		sequenceProcessClip.Add(forwardProcessClip);
		return sequenceProcessClip;
	}

	protected ProcessClip GetFaceToFaceClip()
	{
		if (m_skillHeadProcss.m_owner == null)
		{
			return null;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillHeadProcss.m_skillId);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_skillHeadProcss.m_owner._0024AFC());
		if (sceneActor == null)
		{
			return null;
		}
		if (configDataSkillInfo.IsFadeCamera > 0 && !sceneActor.canRotate)
		{
			return null;
		}
		SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(m_skillHeadProcss.m_destLocation, ActorType.Actor);
		if (sceneActor2 != null && !sceneActor2.canRotate)
		{
			return null;
		}
		if (configDataSkillInfo.IsFadeCamera > 0 && sceneActor2 != null && !sceneActor2.canRotate)
		{
			return null;
		}
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		TurnDirProcessClip turnDirProcessClip = null;
		if (sceneActor.canRotate)
		{
			turnDirProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<TurnDirProcessClip>();
			turnDirProcessClip.actorId = m_skillHeadProcss.m_owner._0024AFC();
			turnDirProcessClip.targetGrid = m_skillHeadProcss.m_destLocation;
			parallelProcessClip.Add(turnDirProcessClip);
		}
		if (configDataSkillInfo != null && (configDataSkillInfo.SkillFlag & 0x800) != 0)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_skillHeadProcss.m_destLocation, _1: true);
			if (actor != null && actor.BattleActor != null && !actor.BattleActor._0024vGC())
			{
				turnDirProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<TurnDirProcessClip>();
				turnDirProcessClip.actorId = actor.ActorId;
				turnDirProcessClip.targetActorId = m_skillHeadProcss.m_owner._0024AFC();
				parallelProcessClip.Add(turnDirProcessClip);
			}
		}
		return parallelProcessClip;
	}

	private ProcessClip GetCameraFocusClip()
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillHeadProcss.m_skillId);
		if (configDataSkillInfo.CameraFocusType == CameraFocusType.CameraFocusType_None)
		{
			return null;
		}
		Grid2D? grid2D = null;
		if (configDataSkillInfo.CameraFocusType == CameraFocusType.CameraFocusType_Self)
		{
			int num = m_skillHeadProcss.m_owner._0024AFC();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
			if (sceneActor != null)
			{
				grid2D = sceneActor.BattleActorInfo.RawLocation;
			}
		}
		else if (configDataSkillInfo.CameraFocusType == CameraFocusType.CameraFocusType_Target)
		{
			grid2D = m_skillHeadProcss.m_destLocation;
		}
		if (grid2D.HasValue)
		{
			CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
			cameraFocusPosProcessClip.lookAtPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D.Value);
			m_sequenceClip.Add(cameraFocusPosProcessClip);
		}
		return null;
	}

	private void BroadCastCombatFlow()
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.CombatFlow_OnPipelineBegin, m_hasOtherAttackInPreSkill);
	}

	private bool HasOtherAttackInPreSkill()
	{
		for (int i = 0; i < m_skillAdapterIndex; i++)
		{
			if (childList.get_Item(i).FindActionProcess<ActionProcessAttackBase>() != null)
			{
				return true;
			}
			if (childList.get_Item(i).FindActionProcess<ActionProcessInnerSkillHead>() != null)
			{
				return true;
			}
			ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = childList.get_Item(i).FindActionProcess<ActionProcessBufTriggerAnnounce>();
			if (actionProcessBufTriggerAnnounce != null && BattleHelper._0024Wub(actionProcessBufTriggerAnnounce.m_triggerBufId))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnRelease()
	{
		m_skillHeadProcss = null;
		m_skillAdapter = null;
		m_sequenceClip = null;
		base.OnRelease();
	}
}
