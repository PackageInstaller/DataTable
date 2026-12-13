using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SkillProcessAdapter : WrapProcessAdapter
{
	private ActionProcessSkillHead m_skillHead;

	private ConfigDataSkillInfo m_skillInfo;

	private int m_attackerId;

	private SceneActorBase m_attacker;

	private SceneActorBase m_hitter;

	private bool m_hasProtecker;

	private BattleSceneActor m_protecker;

	private SequenceProcessClip m_sequenceClip;

	private bool m_isGiant;

	private bool m_needShowAnimation;

	private bool m_hasDeadProcess;

	private CooperateBaseProcessAdapter m_cooperateAdapter;

	private List<AttackBaseProcessAdapter> m_attackProcessAdapterList = new List<AttackBaseProcessAdapter>();

	private AttackBaseProcessAdapter m_mainAttackAdapter;

	private List<WrapProcessAdapter> m_tempWrapProcessAdapterList = new List<WrapProcessAdapter>();

	private List<BlockProcessAdapter> m_processInMainBattleSceneAdapters = new List<BlockProcessAdapter>();

	private List<ActionProcess> m_talismanShowProcessList;

	public ConfigDataSkillInfo skillInfo => m_skillInfo;

	public AttackBaseProcessAdapter mainAttackAdapter => m_mainAttackAdapter;

	public bool isFadeCamera
	{
		get
		{
			if (m_skillInfo != null && m_skillInfo.IsFadeCamera > 0 && m_skillInfo.SkillFuncType != SkillFuncType.SkillFuncType_RushAndReverseAttack && m_skillInfo.SkillFuncType != SkillFuncType.SkillFuncType_TeleportAndSummonRush)
			{
				if (m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_FlySling)
				{
					return GetFlySlingHitter() != null;
				}
				return true;
			}
			return false;
		}
	}

	public bool isGiant => m_isGiant;

	public override ProcessType closeType => ProcessType.ProcessType_SkillTail;

	public ActionProcessSkillHead skillHead => m_skillHead;

	public SceneActorBase attacker => m_attacker;

	public SceneActorBase realHitter
	{
		get
		{
			if (!m_hasProtecker)
			{
				return m_hitter;
			}
			return m_protecker;
		}
	}

	public Grid2D destLocation => m_skillHead.m_destLocation;

	public Grid2D destLocation2 => m_skillHead.m_destLocation2;

	public bool needShowAnimation => m_needShowAnimation;

	protected override void OnClose()
	{
		m_skillHead = openProcess as ActionProcessSkillHead;
		m_attackerId = m_skillHead.m_owner._0024AFC();
		m_attacker = BattleSceneActorManager.Instance.GetSceneActor(m_attackerId);
		m_skillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillHead.m_skillId);
		if (m_attacker != null)
		{
			m_needShowAnimation = BattleUtility.CanShowPerformance(m_attacker.BattleActorInfo, m_skillInfo);
		}
		m_hasProtecker = m_skillHead.m_isTriggerCooperateDefend;
		m_hasDeadProcess = FindActionProcess<ActionProcessDead>() != null;
		m_cooperateAdapter = FindChildBlockAdapter<ActionProcessCooperateProcess>() as CooperateBaseProcessAdapter;
		FindChildsBlockAdapter(_1: true, m_processInMainBattleSceneAdapters);
		FindChildsBlockAdapter(_1: true, m_attackProcessAdapterList);
		foreach (AttackBaseProcessAdapter attackProcessAdapter in m_attackProcessAdapterList)
		{
			if (attackProcessAdapter.skillInfo != null && skillInfo != null && attackProcessAdapter.skillInfo.ID == skillInfo.ID)
			{
				m_mainAttackAdapter = attackProcessAdapter;
				break;
			}
		}
		base.OnClose();
	}

	protected override void OnPrepareGetClip()
	{
		base.OnPrepareGetClip();
		if (m_attacker == null)
		{
			m_attacker = BattleSceneActorManager.Instance.GetSceneActor(m_attackerId);
			if (m_attacker != null)
			{
				m_needShowAnimation = BattleUtility.CanShowPerformance(m_attacker.BattleActorInfo, m_skillInfo);
			}
		}
		if (m_skillInfo != null && m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_FlySling)
		{
			m_hitter = GetFlySlingHitter();
		}
		else if (m_skillInfo != null && (m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_RushAndReverseAttack || m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush))
		{
			m_hitter = null;
		}
		else if (m_skillInfo != null && m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit && m_skillHead.m_destActorId != 0)
		{
			m_hitter = BattleSceneActorManager.Instance.GetSceneActor(m_skillHead.m_destActorId);
		}
		else
		{
			m_hitter = BattleSceneActorManager.Instance.GetSceneActor(m_skillHead.m_destLocation, ActorType.Actor);
		}
		m_protecker = (m_hasProtecker ? BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(m_skillHead.m_cooperateDefenderId) : null);
		if (m_attacker != null && m_attacker.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			m_isGiant = true;
		}
		else if (realHitter != null && realHitter.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			m_isGiant = true;
		}
	}

	private SceneActorBase GetFlySlingHitter()
	{
		if (m_mainAttackAdapter == null || m_mainAttackAdapter.attackProcess == null)
		{
			return null;
		}
		foreach (int item in m_mainAttackAdapter.attackProcess._0024LZA())
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item);
			if (sceneActor != null && sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo._0024Ytb(SceneActorType.Character))
			{
				return sceneActor;
			}
		}
		return null;
	}

	protected override ProcessClip OnGetClip()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_SixXuanXu)
		{
			if (m_talismanShowProcessList == null)
			{
				m_talismanShowProcessList = new List<ActionProcess>();
			}
			m_talismanShowProcessList.Clear();
			TransferActionProcessByProcessType(ProcessType.ProcessType_SixXuanXuTalismanShow, m_talismanShowProcessList, true, true);
			TransferActionProcessByProcessType(ProcessType.ProcessType_SixXuanXuTalismanTask, m_talismanShowProcessList, true, true);
		}
		m_sequenceClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		m_sequenceClip.funcOnCustomCheckCanStart = CheckHitterHp;
		m_sequenceClip.actionOnSkip = OnSkipRootClip;
		m_sequenceClip.Add(GetTalismanShowProcessClip());
		m_sequenceClip.Add(GetCallbackClip(OnCombatStart));
		if (!BattleStaticVar.isSkippingBattlePerformance)
		{
			m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene, m_attackerId));
			if (isFadeCamera && realHitter != null)
			{
				HandleProcessInMainBattleScene();
				m_sequenceClip.Add(SetSceneBloodStateProcessClip.Create(_1: false));
				m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PassiveBlackInFogSwitch2CombatScene, realHitter.ActorId));
				if (needShowAnimation)
				{
					WaitPreBattleProcessClip waitPreBattleProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<WaitPreBattleProcessClip>();
					waitPreBattleProcessClip.isBreak = m_skillHead.m_isBreak;
					waitPreBattleProcessClip.attackerId = m_skillHead.m_owner._0024AFC();
					waitPreBattleProcessClip.hitterId = ((realHitter != null) ? realHitter.ActorId : 0);
					waitPreBattleProcessClip.skillId = m_skillHead.m_skillId;
					waitPreBattleProcessClip.skillAdapter = this;
					m_sequenceClip.Add(waitPreBattleProcessClip);
				}
				else
				{
					ShowCombatUIPanelProcessClip showCombatUIPanelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ShowCombatUIPanelProcessClip>();
					showCombatUIPanelProcessClip.srcId = m_skillHead.m_owner._0024AFC();
					showCombatUIPanelProcessClip.skillId = m_skillHead.m_skillId;
					showCombatUIPanelProcessClip.realHitterId = realHitter.ActorId;
					showCombatUIPanelProcessClip.destLocation = m_skillHead.m_destLocation;
					if (m_cooperateAdapter != null && m_cooperateAdapter.attackProcess != null && m_cooperateAdapter.attackProcess.m_owner != null)
					{
						showCombatUIPanelProcessClip.cooperateActorId = m_cooperateAdapter.attackProcess.m_owner._0024AFC();
					}
					m_sequenceClip.Add(showCombatUIPanelProcessClip);
				}
			}
			else
			{
				List<int> list = new List<int>();
				if (skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit)
				{
					if (FindChildWrapAdapter(ProcessType.ProcessType_AttackBegin) is AttackProcessAdapter attackProcessAdapter)
					{
						for (int i = 0; i < attackProcessAdapter.childList.Count; i++)
						{
							if (attackProcessAdapter.childList.get_Item(i) is AttackBaseProcessAdapter attackBaseProcessAdapter)
							{
								list.AddRange(attackBaseProcessAdapter.attackProcess._0024LZA());
							}
						}
					}
				}
				else
				{
					ActionProcessAttackBase actionProcessAttackBase = FindActionProcess<ActionProcessAttackBase>();
					if (actionProcessAttackBase != null)
					{
						list.AddRange(actionProcessAttackBase._0024LZA());
					}
				}
				foreach (CastSkillProcessAdapter item in m_attackProcessAdapterList.OfType<CastSkillProcessAdapter>())
				{
					if (item.overrideCastBuffId > 0 && item.GetParentOf(ProcessType.ProcessType_SkillHead) == this)
					{
						list.AddRange(item.attackProcess._0024LZA());
					}
				}
				if (skillHead != null)
				{
					list.AddRange(skillHead.m_targetActorIdsPositiveMove);
				}
				if (m_attacker.canRotate)
				{
					m_sequenceClip.Add(GetCallbackClip(() =>
					{
						m_attacker.LookAtGrid2D(destLocation);
					}));
				}
				m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene, m_attacker.ActorId));
				m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.PassiveSwitch2CombatScene, list));
				list.Add(m_attacker.ActorId);
				m_sequenceClip.Add(SceneActorMaterialGrayStateProcessClip.Create(list, _1: true));
				m_sequenceClip.Add(CameraStartSceneOverlayProcessClip.Create(0.2f, 0.1f, SceneOverlayType.Skill));
			}
		}
		if (isFadeCamera && BattlePipelineTimeSetting.Instance.m_isEnableCameraInterval)
		{
			m_sequenceClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_timeBeforeReleaseSkill, _1: true));
		}
		if (isFadeCamera && realHitter != null && needShowAnimation && !BattleStaticVar.isSkippingBattlePerformance)
		{
			BattleUITaskShowActorBattleInfoProcessClip battleUITaskShowActorBattleInfoProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BattleUITaskShowActorBattleInfoProcessClip>();
			battleUITaskShowActorBattleInfoProcessClip.actorInfo1 = m_attacker.BattleActorInfo;
			battleUITaskShowActorBattleInfoProcessClip.actorInfo2 = realHitter.BattleActorInfo;
			battleUITaskShowActorBattleInfoProcessClip.skillId = ((m_skillInfo != null) ? m_skillInfo.ID : 0);
			m_sequenceClip.Add(battleUITaskShowActorBattleInfoProcessClip);
		}
		if (skillInfo.DialogBeforCast != 0 && !BattleLocalManager.Instance.IsReplaying)
		{
			DialogProcessClip dialogProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DialogProcessClip>();
			dialogProcessClip.DialogId = skillInfo.DialogBeforCast;
			m_sequenceClip.Add(dialogProcessClip);
		}
		for (int num = 0; num < childList.Count; num++)
		{
			ProcessAdapter processAdapter = childList.get_Item(num);
			if (!(processAdapter is ProcessInMainBattleSceneAdapter) || BattleStaticVar.isSkippingBattlePerformance)
			{
				m_sequenceClip.Add(processAdapter.GetClip());
			}
		}
		if (isFadeCamera && (m_cooperateAdapter == null || !m_cooperateAdapter.isLastProcess))
		{
			if (m_hasDeadProcess)
			{
				m_sequenceClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_waitTimeBeforeBackSceneDead, _1: true));
			}
			else
			{
				m_sequenceClip.Add(DelayProcessClip.Create(BattlePipelineTimeSetting.Instance.m_waitTimeBeforeBackScene, _1: true));
			}
		}
		if (isFadeCamera)
		{
			ClearCombatEfxProcessClip clearCombatEfxProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ClearCombatEfxProcessClip>();
			m_sequenceClip.Add(clearCombatEfxProcessClip);
		}
		if (!BattleStaticVar.isSkippingBattlePerformance)
		{
			m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene, m_attackerId));
		}
		if (isFadeCamera && !BattleStaticVar.isSkippingBattlePerformance)
		{
			if (realHitter != null)
			{
				m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene, realHitter.ActorId));
				if (needShowAnimation)
				{
					ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
					WaitPostBattleProcessClip waitPostBattleProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<WaitPostBattleProcessClip>();
					waitPostBattleProcessClip.isBreak = skillHead.m_isBreak;
					waitPostBattleProcessClip.attackerId = m_attackerId;
					waitPostBattleProcessClip.hitterId = ((realHitter != null) ? realHitter.ActorId : 0);
					parallelProcessClip.Add(waitPostBattleProcessClip);
					SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
					sequenceProcessClip.Add(DelayProcessClip.Create(0f));
					sequenceProcessClip.Add(GetCallbackClip(OnPostProcessBegin));
					parallelProcessClip.Add(sequenceProcessClip);
					m_sequenceClip.Add(parallelProcessClip);
				}
			}
		}
		else
		{
			m_sequenceClip.Add(GetCallbackClip(BattleSceneActorManager.Instance.RevertAllActorNormalPosition));
		}
		if (isFadeCamera)
		{
			ShowAllActorProcessClip showAllActorProcessClip = ShowAllActorProcessClip.Create(null);
			if (m_skillHead.m_isTriggerCooperateDefend)
			{
				List<int> list2 = new List<int>();
				if (m_protecker != null)
				{
					list2.Add(m_protecker.ActorId);
				}
				if (m_hitter != null)
				{
					list2.Add(m_hitter.ActorId);
				}
				showAllActorProcessClip.exceptSet = list2;
			}
			m_sequenceClip.Add(showAllActorProcessClip);
		}
		else
		{
			List<int> list3 = new List<int> { m_attacker.ActorId };
			if (skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit)
			{
				if (FindChildWrapAdapter(ProcessType.ProcessType_AttackBegin) is AttackProcessAdapter attackProcessAdapter2)
				{
					for (int num2 = 0; num2 < attackProcessAdapter2.childList.Count; num2++)
					{
						if (attackProcessAdapter2.childList.get_Item(num2) is AttackBaseProcessAdapter attackBaseProcessAdapter2)
						{
							list3.AddRange(attackBaseProcessAdapter2.attackProcess._0024LZA());
						}
					}
				}
			}
			else
			{
				ActionProcessAttackBase actionProcessAttackBase2 = FindActionProcess<ActionProcessAttackBase>();
				if (actionProcessAttackBase2 != null)
				{
					list3.AddRange(actionProcessAttackBase2._0024LZA());
				}
			}
			foreach (CastSkillProcessAdapter item2 in m_attackProcessAdapterList.OfType<CastSkillProcessAdapter>())
			{
				if (item2.overrideCastBuffId > 0 && item2.GetParentOf(ProcessType.ProcessType_SkillHead) == this)
				{
					list3.AddRange(item2.attackProcess._0024LZA());
				}
			}
			if (skillHead != null)
			{
				list3.AddRange(skillHead.m_targetActorIdsPositiveMove);
			}
			m_sequenceClip.Add(SetCombatStateProcessClip.Create(SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene, list3));
			m_sequenceClip.Add(SceneActorMaterialGrayStateProcessClip.Create(list3, _1: false));
			m_sequenceClip.Add(FinishSceneOverlayProcessClip.Create(0.5f, SceneOverlayType.Skill));
		}
		m_sequenceClip.Add(SetSceneBloodStateProcessClip.Create(_1: true));
		List<int> list4 = new List<int> { m_attacker.ActorId };
		if (realHitter != null)
		{
			list4.Add(realHitter.ActorId);
		}
		WrapProcessAdapter parentOf = GetParentOf(ProcessType.ProcessType_SkillPipelineBegin);
		if (parentOf != null)
		{
			parentOf.FindChildsWrapAdapter(ProcessType.ProcessType_SkillHead, _1: true, m_tempWrapProcessAdapterList);
			bool flag = m_tempWrapProcessAdapterList.LastOrDefault() == this;
			m_sequenceClip.Add(CombatFlowCombatEndProcessClip.Create(list4, !isFadeCamera, flag));
		}
		else
		{
			m_sequenceClip.Add(CombatFlowCombatEndProcessClip.Create(list4, !isFadeCamera, _1: true));
		}
		m_sequenceClip.Add(GetTalismanTaskProcessClip());
		return m_sequenceClip;
	}

	private void OnPostProcessBegin()
	{
		if (m_cooperateAdapter != null)
		{
			m_cooperateAdapter.ManualOver();
		}
	}

	private void OnSkipRootClip()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.CombatFlow_OnCombatEndByTargetDead);
	}

	private bool CheckHitterHp()
	{
		if (m_attacker == null)
		{
			return false;
		}
		if (m_attacker.BattleActorInfo.Hp <= 0 && (!m_skillHead.m_isInnerSkill || m_skillInfo == null || m_skillInfo.SkillFuncType != SkillFuncType.SkillFuncType_BounceFlyingObjectHit))
		{
			return false;
		}
		if (m_hitter != null)
		{
			return m_hitter.BattleActorInfo.Hp > 0;
		}
		if (m_skillInfo != null && (m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_FlySling || m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_RushAndReverseAttack || m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_TeleportAndSummonRush))
		{
			return true;
		}
		if (m_skillInfo != null)
		{
			for (int i = 0; i < m_skillInfo.GridSelectCond.Count; i++)
			{
				switch (m_skillInfo.GridSelectCond.get_Item(i))
				{
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Friendly:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_MyFacilitie:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_AllTeam:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Everywhere:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Facilitie:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ExceptSelf:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_ExceptSky:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3:
				case SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3:
					continue;
				}
				return false;
			}
		}
		if (isFadeCamera && !BattleStaticVar.isSkippingBattlePerformance && realHitter == null)
		{
			return false;
		}
		return true;
	}

	private void OnCombatStart()
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.CombatFlow_OnCombatBegin, isFadeCamera);
	}

	private ProcessClip GetTalismanShowProcessClip()
	{
		if (m_talismanShowProcessList.IsNullOrEmpty())
		{
			return null;
		}
		int count = m_talismanShowProcessList.Count;
		ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow = null;
		int i;
		for (i = 0; i < count; i++)
		{
			actionProcessSixXuanXuTalismanShow = m_talismanShowProcessList.get_Item(i) as ActionProcessSixXuanXuTalismanShow;
			if (actionProcessSixXuanXuTalismanShow != null)
			{
				break;
			}
		}
		if (actionProcessSixXuanXuTalismanShow == null)
		{
			return null;
		}
		if (!(ActionProcessFactory.CreateProcessClip(actionProcessSixXuanXuTalismanShow) is SixXuanXuTalismanShowProcessClip sixXuanXuTalismanShowProcessClip))
		{
			return null;
		}
		for (int j = i + 1; j < count; j++)
		{
			if (m_talismanShowProcessList.get_Item(j) is ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow2)
			{
				sixXuanXuTalismanShowProcessClip.CombineOtherProcess(actionProcessSixXuanXuTalismanShow2);
			}
		}
		return sixXuanXuTalismanShowProcessClip;
	}

	private ProcessClip GetTalismanTaskProcessClip()
	{
		if (m_talismanShowProcessList.IsNullOrEmpty())
		{
			return null;
		}
		int count = m_talismanShowProcessList.Count;
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		for (int i = 0; i < count; i++)
		{
			if (m_talismanShowProcessList.get_Item(i) is ActionProcessSixXuanXuTalismanTask actionProcessSixXuanXuTalismanTask)
			{
				SixXuanXuTalismanTaskProcessClip sixXuanXuTalismanTaskProcessClip = ActionProcessFactory.CreateProcessClip(actionProcessSixXuanXuTalismanTask) as SixXuanXuTalismanTaskProcessClip;
				sequenceProcessClip.Add(sixXuanXuTalismanTaskProcessClip);
			}
		}
		return sequenceProcessClip;
	}

	private void HandleProcessInMainBattleScene()
	{
		if (m_processInMainBattleSceneAdapters.IsNullOrEmpty())
		{
			return;
		}
		foreach (BlockProcessAdapter processInMainBattleSceneAdapter2 in m_processInMainBattleSceneAdapters)
		{
			if (processInMainBattleSceneAdapter2 is ProcessInMainBattleSceneAdapter processInMainBattleSceneAdapter)
			{
				m_sequenceClip.Add(processInMainBattleSceneAdapter.GetClip());
				processInMainBattleSceneAdapter2.parent?.RemoveChild(processInMainBattleSceneAdapter2);
			}
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		m_skillHead = null;
		m_skillInfo = null;
		m_attackerId = 0;
		m_attacker = null;
		m_hitter = null;
		m_hasProtecker = false;
		m_protecker = null;
		m_sequenceClip = null;
		m_isGiant = false;
		m_attackProcessAdapterList.Clear();
		m_cooperateAdapter = null;
		m_mainAttackAdapter = null;
		WrapProcessAdapter.m_tempAdapterList.Clear();
		m_tempWrapProcessAdapterList.Clear();
		m_talismanShowProcessList?.Clear();
	}

	public override void SendAllProcessEnd()
	{
		base.SendAllProcessEnd();
		if (m_talismanShowProcessList.IsNullOrEmpty())
		{
			return;
		}
		foreach (ActionProcess talismanShowProcess in m_talismanShowProcessList)
		{
			SendProcessEnd(talismanShowProcess);
		}
	}
}
