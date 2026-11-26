using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("使用定点跳跃元素", 0)]
[Category("世界/通用/战斗")]
[Description("给实体添加定点跳跃元素")]
public class EntityJumpElements : WorldUpdatableFlowNode
{
	private bool m_JumpFinished = true;

	private bool m_jumpStarted;

	private AliveEntity m_jumpTarget;

	private int m_jumpTargetEntityId = -1;

	private const int JUMP_ELEMENT_ID = 50025;

	private bool m_isEndChangeStatePending;

	private float m_endChangeStateTimeLeft;

	private const float END_CHANGE_STATE_DURATION = 0.75f;

	private float m_realHeight;

	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput<bool> m_isRelativePosition;

	private ValueInput<Vector3> m_endPos;

	private ValueInput<float> m_landHeight;

	private ValueInput<float> m_gravity;

	protected override void OnStart()
	{
		base.OnStart();
		m_JumpFinished = true;
		m_jumpStarted = false;
		m_jumpTarget = null;
		m_jumpTargetEntityId = -1;
		m_isEndChangeStatePending = false;
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("Input", OnInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_isRelativePosition = AddValueInput<bool>("是否相对位置");
		m_endPos = AddValueInput<Vector3>("结束位置");
		m_landHeight = AddValueInput<float>("最高高度");
		m_gravity = AddValueInput<float>("重力加速度");
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_isEndChangeStatePending = false;
		if (!m_jumpStarted)
		{
			m_jumpTarget = null;
			m_jumpTargetEntityId = -1;
			return;
		}
		AliveEntity jumpTarget = m_jumpTarget;
		int jumpTargetEntityId = m_jumpTargetEntityId;
		m_jumpStarted = false;
		m_JumpFinished = true;
		m_jumpTarget = null;
		m_jumpTargetEntityId = -1;
		if (jumpTarget != null && jumpTarget.IsValid() && jumpTarget.state != null)
		{
			jumpTarget.state.ForceChangeState(EFsmStateType.Idle);
		}
		if (jumpTargetEntityId != -1)
		{
			AliveElementSystem.FreeElement(50025uL, jumpTargetEntityId);
		}
	}

	private void OnInput(Flow f)
	{
		EntityHandle entityHandle = m_entityInput?.value;
		if (entityHandle != null && entityHandle.IsValid())
		{
			AliveEntity aliveEntity = entityHandle.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.state != null && aliveEntity.state.globalData != null && !(aliveEntity.characterMovement == null))
			{
				m_jumpTarget = aliveEntity;
				m_jumpTargetEntityId = aliveEntity.data.entityId;
				m_jumpStarted = true;
				m_JumpFinished = false;
				GuideJumpStateArgs guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
				guideJumpStateArgs.startPos = aliveEntity.transform.position;
				if (m_isRelativePosition.value)
				{
					PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
					guideJumpStateArgs.endPos = playableUnit.Pos + m_endPos.value;
				}
				else
				{
					guideJumpStateArgs.endPos = m_endPos.value;
				}
				guideJumpStateArgs.landHeight = m_landHeight.value;
				guideJumpStateArgs.gravity = m_gravity.value;
				guideJumpStateArgs.callback = OnEndJump;
				aliveEntity.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
				ClassManager.Free(guideJumpStateArgs);
				m_realHeight = aliveEntity.characterMovement.height;
				if (aliveEntity is ControllableEntity)
				{
					aliveEntity.characterMovement.SetHeight(2f * m_realHeight);
				}
				aliveEntity.state.ForceChangeState(EFsmStateType.GuideJump);
				if (!m_JumpFinished)
				{
					AzurWorld.FunctionModuleForbidMgr?.Forbid(EForbidModuleType.SwitchHero);
				}
				return;
			}
		}
		m_JumpFinished = true;
		MJLog.LogError("定点跳跃元素Node没有输入目标Entity");
	}

	private void OnEndJump()
	{
		if (m_jumpStarted)
		{
			m_JumpFinished = true;
			m_jumpStarted = false;
			AzurWorld.FunctionModuleForbidMgr?.EndForbid(EForbidModuleType.SwitchHero);
			if (m_jumpTargetEntityId != -1)
			{
				AliveElementSystem.FreeElement(50025uL, m_jumpTargetEntityId);
			}
			AliveEntity jumpTarget = m_jumpTarget;
			if (jumpTarget is ControllableEntity && jumpTarget.IsValid() && jumpTarget.characterMovement != null)
			{
				jumpTarget.characterMovement.SetHeight(m_realHeight);
				m_isEndChangeStatePending = true;
				m_endChangeStateTimeLeft = 0.75f;
				StartUpdateRunning();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_isEndChangeStatePending)
		{
			return;
		}
		m_endChangeStateTimeLeft -= deltaTime;
		if (m_endChangeStateTimeLeft <= 0f)
		{
			m_isEndChangeStatePending = false;
			StopUpdateRunning();
			AliveEntity jumpTarget = m_jumpTarget;
			if (jumpTarget != null && jumpTarget.IsValid() && jumpTarget.data.animator != null)
			{
				jumpTarget.data.animator.CrossFade("Idle", 0.05f);
			}
		}
	}
}
