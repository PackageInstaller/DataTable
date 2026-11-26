using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("施放技能", 0)]
[Category("WorldNodes/Functions/Entity/技能")]
[Description("描述")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class CastSkill : FlowNode, IRunning, IGraphElement
{
	public enum TargetType
	{
		Position,
		Entity
	}

	[GatherPortsCallback]
	[Name("目标类型", 0)]
	public TargetType targetType;

	private ValueInput<int> slot;

	private FlowInput cast;

	private FlowInput interrupt;

	private EntityInput<EntityHandle> targetEntity;

	private ValueInput<Vector3> targetPosition;

	private ValueInput<Vector3> offset;

	private FlowOutput then;

	private FlowOutput finished;

	private SkillProperty.Skill m_skill;

	private Flow m_flow;

	public override string name
	{
		get
		{
			if (m_skill != null && !(m_skill.config == null))
			{
				return $"施放技能[{m_skill.config.skillId}]";
			}
			return "施放技能";
		}
	}

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		cast = AddFlowInput("Cast", OnCast);
		interrupt = AddFlowInput("Interrupt", OnInterrupt);
		slot = AddValueInput<int>("技能槽位", "slot");
		if (targetType == TargetType.Position)
		{
			targetPosition = AddValueInput<Vector3>("目标位置", "targetPosition");
		}
		else if (targetType == TargetType.Entity)
		{
			targetEntity = AddEntityInput<EntityHandle>("目标Entity", "targetEntity");
		}
		offset = AddValueInput<Vector3>("Offset");
		then = AddFlowOutput("Then");
		finished = AddFlowOutput("Finished");
	}

	private void OnCast(Flow f)
	{
		m_flow = f;
		m_skill = aliveEntity.data.skillProperty.GetSkillBySlot(slot.value);
		if (m_skill == null)
		{
			Error($"技能槽位{slot.value}没有技能");
		}
		else
		{
			Vector3 vector = Vector3.zero;
			if (targetType == TargetType.Position)
			{
				vector = targetPosition.value + offset.value;
			}
			else if (targetType == TargetType.Entity)
			{
				if (targetEntity.value == null)
				{
					return;
				}
				aliveEntity.data.SetLockTarget(targetEntity.value);
				vector = targetEntity.value.entity.data.transform.position + offset.value;
			}
			aliveEntity.data.SetLockPosition(vector);
			if (m_skill.id != aliveEntity.data.skillSyncInfo.curSkillId)
			{
				InterruptSkill();
			}
			SkillStart();
		}
		flowGraph.StartRunning(this);
		m_flow.Call(then);
	}

	private void OnInterrupt(Flow f)
	{
		if (isRunning && aliveEntity.data.skillSyncInfo.curSkillId == m_skill?.id)
		{
			InterruptSkill();
			flowGraph.StopRunning(this);
			m_flow.Call(finished);
		}
	}

	public void Running()
	{
		if (m_skill == null || aliveEntity.data.skillSyncInfo.curSkillId != m_skill.id)
		{
			flowGraph.StopRunning(this);
			m_flow.Call(finished);
		}
	}

	private void InterruptSkill()
	{
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		aliveEntity.Transmit(ETransmitType.SkillStop, args);
	}

	private void SkillStart()
	{
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = m_skill.id;
		skillTransmitArgs.isRotateToTarget = false;
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}
}
