using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("玩家锁定 奔跑or步行", 0)]
[Category("世界/通用/战斗")]
[Description("玩家未在坐骑上时 锁定为奔跑or步行 如果设置了屏蔽待机动作，节点就需要成对使用")]
public class SwitchWalkMove : WorldFlowNode
{
	[Name("切换时是否飘字", 0)]
	public bool m_ShowToast;

	[Name("是否锁定奔跑or步行", 0)]
	public bool m_IsLock;

	[Name("是否屏蔽待机动作", 0)]
	public bool m_PausePersonalAnim;

	[Name("上一次切换前的状态", 0)]
	public BBParameter<bool> m_SwitchState;

	[Name("IgnorePetCatchHandle", 0)]
	public BBParameter<int> m_IgnorePetCatchHandle;

	private bool? m_lastExplicitState;

	private bool m_originalRecorded;

	private PlayerData m_jumpLockPlayerData;

	private int m_jumpLockHandle;

	protected override void RegisterPorts()
	{
		AddFlowInput("奔跑", OnRun);
		AddFlowInput("步行", OnWalk);
		AddFlowInput("恢复上一次状态", ResumeLastState);
	}

	private void OnSwitchControlEntity(EEventType type, BaseEventArgs args)
	{
		if (m_lastExplicitState.HasValue)
		{
			TriggerSwitchWalkMove(m_lastExplicitState.Value);
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		EventManager.AddEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
	}

	protected override void OnStop()
	{
		base.OnStop();
		EventManager.RemoveEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		m_IsLock = false;
		m_lastExplicitState = null;
		m_originalRecorded = false;
		bool flag = ReleaseJumpLockHandle();
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid() || !(mainPlayer.entity is PlayerEntity playerEntity) || !playerEntity.IsValid())
		{
			return;
		}
		playerEntity.data.SetPlayerWalkMoveLock(isLock: false);
		playerEntity.data.SetOnWalk(m_SwitchState.value);
		playerEntity.Transmit(ETransmitType.CastInput, null);
		if (flag)
		{
			EntityHandle controllingEntity = playerEntity.data.controllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
			{
				aliveEntity.data.characterControlProperty.openObstacleCrossing = true;
			}
		}
		if (m_PausePersonalAnim)
		{
			playerEntity.Transmit(ETransmitType.PlayableOperateIdleBehavior, null);
		}
	}

	private void OnRun(Flow f)
	{
		TriggerSwitchWalkMove(isWalk: false);
	}

	private void OnWalk(Flow f)
	{
		TriggerSwitchWalkMove(isWalk: true);
	}

	private void ResumeLastState(Flow f)
	{
		TriggerSwitchWalkMove(m_SwitchState.value, isResumeState: true);
	}

	private void ApplyWalkState(PlayerEntity mainPlayer, AliveEntity controllingEntity, bool isWalk)
	{
		mainPlayer.data.SetOnWalk(isWalk);
		controllingEntity.data.animator.SetBool(AnimParamHash.Walk, isWalk);
		GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = isWalk;
		controllingEntity.Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		groundIKClothConstraintTransmitArgs.Free();
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = (isWalk ? 1 : 0);
		controllingEntity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
	}

	private void ReleaseJumpLock(PlayerEntity mainPlayer, AliveEntity controllingEntity)
	{
		if (ReleaseJumpLockHandle())
		{
			mainPlayer.data.SetPlayerWalkMoveLock(isLock: false);
			controllingEntity.data.controlProperty.SetCanSkill(canSkill: true);
			controllingEntity.data.controlProperty.SetCanAttack(canAttack: true);
			controllingEntity.data.characterControlProperty.openObstacleCrossing = true;
		}
	}

	private bool ReleaseJumpLockHandle()
	{
		PlayerData playerData = m_jumpLockPlayerData;
		int num = m_jumpLockHandle;
		if (playerData == null)
		{
			EntityHandle mainPlayer = EntityManager.MainPlayer;
			if (mainPlayer != null && mainPlayer.IsValid() && mainPlayer.entity is PlayerEntity playerEntity && playerEntity.IsValid())
			{
				playerData = playerEntity.data;
				num = m_IgnorePetCatchHandle.value;
			}
		}
		m_jumpLockPlayerData = null;
		m_jumpLockHandle = 0;
		if (playerData == null || num == 0)
		{
			return false;
		}
		playerData.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreJump, num);
		return true;
	}

	private void ApplyJumpLock(PlayerEntity mainPlayer, AliveEntity controllingEntity)
	{
		if (m_IsLock)
		{
			mainPlayer.data.SetPlayerWalkMoveLock(isLock: true);
			controllingEntity.data.controlProperty.SetCanSkill(canSkill: false);
			controllingEntity.data.controlProperty.SetCanAttack(canAttack: false);
			controllingEntity.data.characterControlProperty.openObstacleCrossing = false;
			int num = mainPlayer.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreJump);
			m_jumpLockPlayerData = mainPlayer.data;
			m_jumpLockHandle = num;
			m_IgnorePetCatchHandle.value = num;
		}
	}

	private void TriggerSwitchWalkMove(bool isWalk, bool isResumeState = false)
	{
		if (!isResumeState)
		{
			m_lastExplicitState = isWalk;
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid() || !(mainPlayer.entity is PlayerEntity playerEntity) || !playerEntity.IsValid())
		{
			return;
		}
		EntityHandle controllingEntity = playerEntity.data.controllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.entityType != EEntityType.Mount)
		{
			ReleaseJumpLock(playerEntity, aliveEntity);
			playerEntity.Transmit(ETransmitType.CastInput, null);
			if (m_ShowToast)
			{
				WalkMoveUtility.ShowSwitchFlyMsg(isWalk);
			}
			if (!isResumeState && !m_originalRecorded)
			{
				m_SwitchState.value = playerEntity.data.onWalk;
				m_originalRecorded = true;
			}
			ApplyWalkState(playerEntity, aliveEntity, isWalk);
			if (isResumeState)
			{
				m_lastExplicitState = null;
				m_originalRecorded = false;
			}
			if (m_PausePersonalAnim)
			{
				playerEntity.Transmit(ETransmitType.PlayableOperateIdleBehavior, null);
			}
			if (!isResumeState)
			{
				ApplyJumpLock(playerEntity, aliveEntity);
			}
		}
	}
}
