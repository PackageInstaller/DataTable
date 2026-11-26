using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("设置主控幽灵状态", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("此节点必须为在同一实例中成对设置进出\n原实现使用GhostState，不妥，现改为隐藏渲染，关闭碰撞，无视重力")]
public class SetPlayerToGhostNode : FlowNode
{
	private FlowOutput m_Out;

	private EntityHandle m_AffectedEntity;

	private LayerMask m_OriginalCollisionLayers;

	private int m_AffectedEntityId = -1;

	private bool m_OriginalConstrainToGround;

	private bool m_HasCharacterMovement;

	private bool m_IsApplied;

	protected override void RegisterPorts()
	{
		AddFlowInput("进入幽灵状态", OnEnableGhost);
		AddFlowInput("退出幽灵状态", OnDisableGhost);
		m_Out = AddFlowOutput("Out");
	}

	private void OnEnableGhost(Flow f)
	{
		ApplyPlayerGhost();
		m_Out.Call(f);
	}

	private void OnDisableGhost(Flow f)
	{
		RestorePlayer();
		m_Out.Call(f);
	}

	protected override void OnReset()
	{
		RestorePlayer();
		base.OnReset();
	}

	public override void OnGraphStoped()
	{
		RestorePlayer();
		base.OnGraphStoped();
	}

	private void ApplyPlayerGhost()
	{
		if (m_IsApplied)
		{
			return;
		}
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		AliveEntity aliveEntity = playerMainControl?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		m_AffectedEntity = playerMainControl;
		m_AffectedEntityId = aliveEntity.data.entityId;
		m_IsApplied = true;
		Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement = aliveEntity.characterMovement;
		m_HasCharacterMovement = characterMovement != null;
		if (m_HasCharacterMovement)
		{
			m_OriginalCollisionLayers = characterMovement.collisionLayers;
			m_OriginalConstrainToGround = characterMovement.constrainToGround;
			characterMovement.velocity = Vector3.ProjectOnPlane(characterMovement.velocity, aliveEntity.data.characterControlProperty.GetGravityVector());
			characterMovement.PauseGroundConstraint();
			characterMovement.constrainToGround = false;
			characterMovement.collisionLayers = LayerMask.GetMask("Nothing");
		}
		aliveEntity.state.globalData.gravityvelocity = Vector3.zero;
		aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		aliveEntity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.WorldControl);
		aliveEntity.data.controlProperty.SetCanSkill(canSkill: false);
		aliveEntity.data.controlProperty.SetCanAttack(canAttack: false);
		aliveEntity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: false, m_AffectedEntityId);
	}

	private void RestorePlayer()
	{
		if (!m_IsApplied)
		{
			return;
		}
		AliveEntity aliveEntity = m_AffectedEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			if (m_HasCharacterMovement && aliveEntity.characterMovement != null)
			{
				aliveEntity.characterMovement.collisionLayers = m_OriginalCollisionLayers;
				aliveEntity.characterMovement.constrainToGround = m_OriginalConstrainToGround;
			}
			aliveEntity.state.globalData.gravityvelocity = Vector3.zero;
			aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
			aliveEntity.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.WorldControl);
			aliveEntity.data.controlProperty.SetCanSkill(canSkill: true);
			aliveEntity.data.controlProperty.SetCanAttack(canAttack: true);
			aliveEntity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		}
		if (m_AffectedEntityId >= 0)
		{
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(show: true, m_AffectedEntityId);
		}
		m_AffectedEntity = null;
		m_AffectedEntityId = -1;
		m_OriginalCollisionLayers = default;
		m_OriginalConstrainToGround = false;
		m_HasCharacterMovement = false;
		m_IsApplied = false;
	}
}
