using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class AttackBaseProcessAdapter : BlockProcessAdapter
{
	protected ActionProcessAttackBase m_attackProcess;

	protected AttackBaseProcessAdapter m_nextAttackProcessAdapter;

	protected SkillProcessAdapter m_skillAdapter;

	protected SkillProcessAdapter m_skillAdapterForTarget;

	protected SceneActorBase m_attacker;

	protected ConfigDataSkillInfo m_skillInfo;

	protected ConfigDataDramaBehavior m_dramaBehavior;

	protected CharacterMotion m_characterMotion;

	protected DramaSequenceAnimationWrap m_dramaWrap;

	protected int m_dramaBehaviourId;

	protected int m_overrideAttackEfxId;

	protected Action m_actionOnEnd;

	protected AttackDramaHandler m_dramaHandler = new AttackDramaHandler();

	public ActionProcessAttackBase attackProcess => m_attackProcess;

	public ActionProcessAttackBase nextAttackProcess
	{
		get
		{
			if (m_nextAttackProcessAdapter == null)
			{
				return null;
			}
			return m_nextAttackProcessAdapter.attackProcess;
		}
	}

	public AttackBaseProcessAdapter nextAttackProcessAdapter => m_nextAttackProcessAdapter;

	public ActionProcessSkillHead skillHeadProcess
	{
		get
		{
			if (m_skillAdapter == null)
			{
				return null;
			}
			return m_skillAdapter.openProcess as ActionProcessSkillHead;
		}
	}

	public SkillProcessAdapter skillAdapter => m_skillAdapter;

	public SkillProcessAdapter skillAdapterForTarget => m_skillAdapterForTarget;

	public ConfigDataSkillInfo skillInfo => m_skillInfo;

	public ConfigDataDramaBehavior dramaBehavior => m_dramaBehavior;

	public DramaSequenceAnimationWrap dramaWrap => m_dramaWrap;

	public bool needShowAnimation
	{
		get
		{
			if (m_skillAdapter == null)
			{
				return true;
			}
			return m_skillAdapter.needShowAnimation;
		}
	}

	public CharacterMotion characterMotion => m_characterMotion;

	public SceneActorBase attacker => m_attacker;

	public int overrideAttackEfxId
	{
		get
		{
			return m_overrideAttackEfxId;
		}
		set
		{
			m_overrideAttackEfxId = value;
		}
	}

	public virtual int pullScreenId => m_skillInfo.ID;

	public virtual bool isSkillPullScreen => true;

	public virtual bool needWaitMainDramaTimelineEnd => true;

	public virtual bool needBlendTriggerOnEnd => true;

	public virtual bool isScenePerformance
	{
		get
		{
			if (m_skillAdapter != null)
			{
				return !m_skillAdapter.isFadeCamera;
			}
			return true;
		}
	}

	public virtual bool needFullAnim
	{
		get
		{
			if (m_skillAdapter != null && m_skillAdapter.skillInfo != null)
			{
				return m_skillAdapter.skillInfo.IsFadeCamera != 1;
			}
			return true;
		}
	}

	public virtual bool isFastPerformance => false;

	protected override void OnInit()
	{
		m_attackProcess = FindActionProcess<ActionProcessAttackBase>();
		m_skillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_attackProcess.m_skillId);
	}

	public override void OnRelease()
	{
		m_attackProcess = null;
		m_nextAttackProcessAdapter = null;
		m_skillAdapter = null;
		m_skillAdapterForTarget = null;
		m_attacker = null;
		m_skillInfo = null;
		m_dramaBehavior = null;
		m_characterMotion = null;
		m_actionOnEnd = null;
		m_dramaWrap = null;
		m_dramaBehaviourId = 0;
		m_overrideAttackEfxId = 0;
		m_dramaHandler.Clear();
		base.OnRelease();
	}

	protected override void OnPrepareGetClip()
	{
		int num = m_attackProcess.m_owner._0024AFC();
		m_attacker = BattleSceneActorManager.Instance.GetSceneActor(num);
		m_skillAdapter = GetParentOf(ProcessType.ProcessType_SkillHead) as SkillProcessAdapter;
		if (GetParentOf(ProcessType.ProcessType_SkillPipelineBegin) is SkillPipelineProcessAdapter skillPipelineProcessAdapter)
		{
			m_skillAdapterForTarget = skillPipelineProcessAdapter.skillAdapter;
		}
		m_nextAttackProcessAdapter = GetNextAttackActionProcessAdapter();
		m_dramaBehavior = GetDramaBehavior();
		InitDramaWrap();
		if (m_dramaWrap != null && m_attacker != null)
		{
			m_characterMotion = m_attacker.GetCharacterMotion(m_dramaWrap.gameObject.name);
		}
		if (m_characterMotion == null)
		{
			m_characterMotion = new CharacterMotion();
		}
		m_dramaHandler.Init(this);
	}

	protected override void OnCollectStaticResources(BattleResourcePlan _1)
	{
		base.OnCollectStaticResources(_1);
		if (_1 != null && m_attackProcess != null && m_attackProcess.m_owner != null && m_skillInfo != null)
		{
			int num = m_attackProcess.m_owner._0024AFC();
			m_attacker = BattleSceneActorManager.Instance.GetSceneActor(num);
			m_skillAdapter = GetParentOf(ProcessType.ProcessType_SkillHead) as SkillProcessAdapter;
			m_skillAdapterForTarget = (GetParentOf(ProcessType.ProcessType_SkillPipelineBegin) as SkillPipelineProcessAdapter)?.skillAdapter;
			m_dramaBehavior = GetDramaBehavior();
			_1.SetContext(m_skillInfo.ID, num);
			new BattleResourceCollectContext(num).AddDramaBehavior(_1, m_dramaBehavior, GetType().Name);
		}
	}

	protected override void OnCollectRuntimeResources(BattleResourcePlan _1)
	{
		if (_1 != null && m_attackProcess != null && m_attackProcess.m_owner != null && (isScenePerformance || needShowAnimation))
		{
			int num = m_attackProcess.m_owner._0024AFC();
			_1.SetContext((m_skillInfo != null) ? m_skillInfo.ID : 0, num);
			BattleResourceCollectContext battleResourceCollectContext = new BattleResourceCollectContext(num);
			battleResourceCollectContext.AddDramaBehavior(_1, m_dramaBehavior, GetType().Name);
			m_dramaHandler.CollectBattleResources(battleResourceCollectContext, _1);
		}
	}

	protected virtual ConfigDataDramaBehavior GetDramaBehavior()
	{
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = null;
		if (m_attacker != null && m_attacker.BattleActorInfo != null)
		{
			configDataCharacterShowInfo = m_attacker.BattleActorInfo.CharacterShowInfo;
		}
		m_dramaBehaviourId = BattleHelper._0024zub(configDataCharacterShowInfo, m_skillInfo, m_attackProcess.Type, m_attackProcess);
		return ConfigDataLoader.Instance.GetConfigDataDramaBehavior(m_dramaBehaviourId);
	}

	protected sealed override ProcessClip OnGetClip()
	{
		if (!CheckPerformance())
		{
			return GetLastDramaFinishClip(null);
		}
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.funcOnCustomCheckCanStart = CheckCanPlayPerformance;
		sequenceProcessClip.Add(OnGetResetClip());
		sequenceProcessClip.Add(OnGetPerformanceClip());
		return sequenceProcessClip;
	}

	protected override bool CheckInit()
	{
		if (m_attackProcess == null)
		{
			Debug.LogError("没有攻击的Process");
			return false;
		}
		if (m_attacker == null)
		{
			Debug.LogError("没有攻击者");
			return false;
		}
		if (m_skillInfo == null)
		{
			Debug.LogError("找不到技能：" + m_attackProcess.m_skillId);
			return false;
		}
		return true;
	}

	protected virtual bool CheckPerformance()
	{
		if (dramaWrap == null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((m_attacker != null && m_attacker.BattleActorInfo != null) ? m_attacker.BattleActorInfo.CharacterShowInfo : null);
			Debug.LogError($"找不到Drama: {((m_dramaBehavior != null) ? m_dramaBehavior.Animation : m_dramaBehaviourId.ToString())}, SkillId: {m_skillInfo.ID}, AttackType: {m_attackProcess.Type}, ActorId: {((m_attacker != null) ? m_attacker.ActorId : 0)}, ConfigId: {((m_attackProcess.m_owner != null) ? m_attackProcess.m_owner._0024QFC() : 0)}, CharacterShowId: {configDataCharacterShowInfo?.ID ?? 0}, ResPath: {((configDataCharacterShowInfo != null) ? configDataCharacterShowInfo.ResPath : string.Empty)}, DramaBehaviorId: {m_dramaBehaviourId}");
			return false;
		}
		return !BattleStaticVar.isSkippingBattlePerformance;
	}

	public virtual bool CheckCanPlayPerformance()
	{
		return true;
	}

	protected virtual ProcessClip OnGetResetClip()
	{
		if (!isScenePerformance)
		{
			return GetCallbackClip(() =>
			{
				if (m_attacker != null)
				{
					m_attacker.SetRootMotionEnable();
				}
			});
		}
		return null;
	}

	protected virtual ProcessClip OnGetPerformanceClip()
	{
		return null;
	}

	protected virtual DramaSequenceAnimationWrap GetDramaWrap()
	{
		if (m_dramaBehavior == null || string.IsNullOrEmpty(m_dramaBehavior.Animation))
		{
			return null;
		}
		return m_attacker.DramaContainer._0024oub(m_dramaBehavior.Animation);
	}

	protected virtual ProcessClip GetOtherProcessClip()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		for (int i = 0; i < m_processList.Count; i++)
		{
			if (m_processList.get_Item(i).m_trigerByProcessId == 0)
			{
				parallelProcessClip.Add(GetTriggeredProcessClip(m_processList.get_Item(i)));
			}
		}
		return parallelProcessClip;
	}

	protected ProcessClip GetTriggeredProcessClip(ActionProcess _1)
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		ProcessClip processClip = CreateProcessClipInternal(_1, m_attackProcess);
		sequenceProcessClip.Add(processClip);
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		for (int i = 0; i < m_processList.Count; i++)
		{
			if (m_processList.get_Item(i).m_trigerByProcessId == _1.m_id)
			{
				parallelProcessClip.Add(GetTriggeredProcessClip(m_processList.get_Item(i)));
			}
		}
		sequenceProcessClip.Add(parallelProcessClip);
		return sequenceProcessClip;
	}

	protected ProcessClip GetLastDramaFinishClip(ProcessClip _1)
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.Add(_1);
		sequenceProcessClip.Add(GetPreEndClip());
		sequenceProcessClip.Add(GetOtherProcessClip());
		sequenceProcessClip.Add(GetEndProcessClip());
		if (m_actionOnEnd != null)
		{
			sequenceProcessClip.Add(GetCallbackClip(m_actionOnEnd));
		}
		return sequenceProcessClip;
	}

	protected virtual ProcessClip GetPreEndClip()
	{
		return null;
	}

	protected virtual ProcessClip GetEndProcessClip()
	{
		return null;
	}

	public bool IsSwitchActorCamp()
	{
		if (nextAttackProcess == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = nextAttackProcess.m_owner._0024GFC()._0024hHA();
		BattleTeamType battleTeamType2 = FindActionProcess<ActionProcessAttackBase>().m_owner._0024GFC()._0024hHA();
		return !TeamUtility.IsFriendTeamType(battleTeamType, battleTeamType2);
	}

	protected AttackBaseProcessAdapter GetNextAttackActionProcessAdapter()
	{
		WrapProcessAdapter wrapProcessAdapter = null;
		ProcessAdapter processAdapter = null;
		ProcessAdapter processAdapter2 = this;
		while (processAdapter2.parent != null)
		{
			if (processAdapter2.parent.openType == ProcessType.ProcessType_SkillHead)
			{
				wrapProcessAdapter = processAdapter2.parent;
				processAdapter = processAdapter2;
				break;
			}
			processAdapter2 = processAdapter2.parent;
		}
		if (wrapProcessAdapter == null)
		{
			return null;
		}
		while (true)
		{
			processAdapter = wrapProcessAdapter.GetNextAdapter(processAdapter);
			if (processAdapter == null)
			{
				break;
			}
			if (processAdapter.FindActionProcess<ActionProcessAttackBase>() != null)
			{
				if (processAdapter is AttackBaseProcessAdapter)
				{
					return processAdapter as AttackBaseProcessAdapter;
				}
				if (processAdapter is WrapProcessAdapter wrapProcessAdapter2 && wrapProcessAdapter2.FindChildBlockAdapter<ActionProcessAttackBase>() is AttackBaseProcessAdapter result)
				{
					return result;
				}
			}
		}
		return null;
	}

	public virtual float GetOnHitMoveLength(int _1)
	{
		return 0f;
	}

	public bool HasExpStatus(FightLogicFlag _1)
	{
		if (_1 == FightLogicFlag.FightLogicFlag_NearDeath && FindActionProcessByProcessType(ProcessType.ProcessType_Dead) != null)
		{
			return true;
		}
		return false;
	}

	public ProcessClip CreateProcessClipInternal(ActionProcess _1, ActionProcessAttackBase _1)
	{
		ActionProcessClip actionProcessClip = null;
		switch (_1.Type)
		{
		case ProcessType.ProcessType_Heal:
		{
			HealProcessClip healProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<HealProcessClip>();
			healProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			actionProcessClip = healProcessClip;
			break;
		}
		case ProcessType.ProcessType_OnHit:
		{
			OnHitProcessClip onHitProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<OnHitProcessClip>();
			onHitProcessClip.skillId = _1.m_skillId;
			onHitProcessClip.skipWaitPerformance = isFastPerformance;
			onHitProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			onHitProcessClip.attackAdapter = this;
			actionProcessClip = onHitProcessClip;
			break;
		}
		case ProcessType.ProcessType_Dead:
		{
			DeadProcessClip deadProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DeadProcessClip>();
			deadProcessClip.skillId = _1.m_skillId;
			deadProcessClip.attackSign = _1.m_changeedSign ?? m_skillInfo.ActorSign;
			deadProcessClip.attackAdapter = this;
			deadProcessClip.skipHandle = m_nextAttackProcessAdapter != null;
			actionProcessClip = deadProcessClip;
			break;
		}
		case ProcessType.ProcessType_AttachBuf:
		{
			AttachBufProcessClip attachBufProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<AttachBufProcessClip>();
			attachBufProcessClip.skillId = _1.m_skillId;
			attachBufProcessClip.skipWaitEffect = isFastPerformance;
			attachBufProcessClip.attackAdapter = this;
			actionProcessClip = attachBufProcessClip;
			break;
		}
		case ProcessType.ProcessType_Summon:
		{
			SummonProcessClip summonProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SummonProcessClip>();
			summonProcessClip.overrideEfxId = ((m_dramaBehavior != null) ? m_dramaBehavior.SummonEffect : 0);
			summonProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			actionProcessClip = summonProcessClip;
			break;
		}
		case ProcessType.ProcessType_Teleport:
		{
			TeleportProcessClip teleportProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<TeleportProcessClip>();
			teleportProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			actionProcessClip = teleportProcessClip;
			break;
		}
		case ProcessType.ProcessType_PassiveMove:
		{
			PassiveMoveProcessClip passiveMoveProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<PassiveMoveProcessClip>();
			passiveMoveProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			actionProcessClip = passiveMoveProcessClip;
			break;
		}
		case ProcessType.ProcessType_ExchangePosition:
		{
			ExchangePositionProcessClip exchangePositionProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ExchangePositionProcessClip>();
			exchangePositionProcessClip.isHandledBefore = m_dramaHandler.IsProcessHandled(_1);
			actionProcessClip = exchangePositionProcessClip;
			break;
		}
		}
		if (actionProcessClip != null)
		{
			actionProcessClip.SetActionProcess(_1);
			actionProcessClip.isScenePerformance = isScenePerformance;
			if (actionProcessClip is SummonProcessClip { isHandledBefore: false } summonProcessClip2)
			{
				summonProcessClip2.PrepareFacility();
			}
			return actionProcessClip;
		}
		return ActionProcessFactory.CreateProcessClip(_1);
	}

	protected float GetActionsInterval()
	{
		if (nextAttackProcess == null || nextAttackProcess.Type == ProcessType.ProcessType_CooperateAttack)
		{
			return 0f;
		}
		WrapProcessAdapter parentOf = GetParentOf(ProcessType.ProcessType_SkillHead);
		if (parentOf != null)
		{
			NormalActDelayContainer.ActGroup actGroup = null;
			foreach (NormalActDelayContainer.ActGroup actGroup2 in NormalActDelayContainer.Instance.m_actGroups)
			{
				bool flag = true;
				int num = 0;
				foreach (ProcessAdapter child in parentOf.childList)
				{
					if (num == actGroup2.m_actsList.Count)
					{
						flag = false;
						break;
					}
					ProcessType processType = BattleHelper._0024Yub(actGroup2.m_actsList.get_Item(num).m_actType);
					ActionProcessAttackBase actionProcessAttackBase = child.FindActionProcess<ActionProcessAttackBase>();
					if (actionProcessAttackBase != null && actionProcessAttackBase.Type != ProcessType.ProcessType_CooperateAttack)
					{
						num++;
						if (actionProcessAttackBase.Type != processType)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					actGroup = actGroup2;
					break;
				}
			}
			if (actGroup != null)
			{
				for (int i = 0; i < actGroup.m_actsList.Count; i++)
				{
					if (BattleHelper._0024Yub(actGroup.m_actsList.get_Item(i).m_actType) == m_attackProcess.Type)
					{
						return actGroup.m_actsList.get_Item(i).m_delayTime;
					}
				}
			}
		}
		return 0f;
	}

	protected ProcessClip GetVoiceClip(string _1)
	{
		if (m_attacker == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		return GetCallbackClip(() =>
		{
			AudioPlayUtility.Play3DSound(_1, m_attacker.soundRoot);
		});
	}

	protected ProcessClip GetVoiceClip()
	{
		if (m_attacker == null || m_attacker.BattleActorInfo == null || m_skillInfo == null)
		{
			return null;
		}
		ConfigDataCharacterShowInfo characterShowInfo = m_attacker.BattleActorInfo.CharacterShowInfo;
		if (characterShowInfo == null)
		{
			return null;
		}
		string text = string.Empty;
		foreach (SpecifySkillVoiceInfo specifySkillVoice in characterShowInfo.SpecifySkillVoiceList)
		{
			if (specifySkillVoice.SkillId == m_skillInfo.ID)
			{
				text = specifySkillVoice.Voice;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = characterShowInfo.DefaultSkillVoice;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return GetVoiceClip(text);
	}

	public void RegisterEnd(Action _1)
	{
		m_actionOnEnd = _1;
	}

	public override void TransferActionProcessByProcessType(ProcessType _1, List<ActionProcess> _1, bool _1 = false, bool _1 = false)
	{
		if (_1)
		{
			base.TransferActionProcessByProcessType(_1, _1, _1, _1: true);
		}
	}

	protected void InitDramaWrap()
	{
		if (m_dramaBehavior == null || m_attacker == null)
		{
			return;
		}
		m_dramaWrap = m_attacker.DramaContainer._0024oub(m_dramaBehavior.Animation);
		if (!(m_dramaWrap == null) || string.IsNullOrEmpty(m_dramaBehavior.Path))
		{
			return;
		}
		if (!Singleton<BattleResourceScheduler>.Instance.TryGetResource<GameObject>(m_dramaBehavior.Path, out var ))
		{
			Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(m_dramaBehavior.Path, "AttackBaseProcessAdapter.InitDramaWrap");
			 = ResourceManager.Instance.LoadAssetSync<GameObject>(m_dramaBehavior.Path);
			Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(m_dramaBehavior.Path, );
		}
		if (!( != null))
		{
			return;
		}
		if (string.IsNullOrEmpty(m_dramaBehavior.Animation))
		{
			m_dramaWrap = .GetComponent<DramaSequenceAnimationWrap>();
			return;
		}
		DramaSequenceAnimationWrap[] componentsInChildren = .GetComponentsInChildren<DramaSequenceAnimationWrap>();
		foreach (DramaSequenceAnimationWrap dramaSequenceAnimationWrap in componentsInChildren)
		{
			if (dramaSequenceAnimationWrap.name == m_dramaBehavior.Animation)
			{
				m_dramaWrap = dramaSequenceAnimationWrap;
				break;
			}
		}
		m_attacker.DramaContainer._0024Oub(m_dramaBehavior.Animation, m_dramaWrap);
	}
}
