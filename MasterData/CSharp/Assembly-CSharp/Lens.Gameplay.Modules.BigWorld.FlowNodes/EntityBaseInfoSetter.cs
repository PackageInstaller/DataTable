using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("基础属性设置", 0)]
[Category("Functions/Entity")]
[Description("物件基础属性(除battle_Info之外的)")]
[ContextDefinedOutputs(new Type[] { typeof(AliveEntity) })]
public class EntityBaseInfoSetter : FlowNode
{
	private FlowInput cast;

	private FlowOutput then;

	private Flow m_flow;

	private ValueInput<bool> barrier;

	private ValueInput<bool> lockCheck;

	private ValueInput<bool> aiLockCheck;

	private ValueInput<bool> risingDamageText;

	private ValueInput<bool> independenceRisingDamageText;

	private Collider collider;

	protected override void RegisterPorts()
	{
		cast = AddFlowInput("Set", OnSet);
		barrier = AddValueInput<bool>("是否阻挡{碰撞tag}", "barrier");
		lockCheck = AddValueInput<bool>("是否能被锁定", "lockCheck");
		aiLockCheck = AddValueInput<bool>("是否能被AI锁定", "aiLockCheck");
		risingDamageText = AddValueInput<bool>("受伤时是否跳字", "risingDamageText");
		independenceRisingDamageText = AddValueInput<bool>("造成伤害跳字是否独立", "independenceRisText");
		then = AddFlowOutput("Then");
	}

	private void OnSet(Flow f)
	{
		m_flow = f;
		aliveEntity.data.SetCanBeCollisionChecked(lockCheck.value);
		aliveEntity.data.banishProperty.SetCanBeSelected(aiLockCheck.value);
		if (!aliveEntity.IsDataNull())
		{
			if (collider == null)
			{
				collider = aliveEntity.data.transform.gameObject.GetComponentInChildren<Collider>();
			}
			if (collider != null)
			{
				collider.isTrigger = !barrier.value;
			}
		}
		aliveEntity.data.damageRecordProperty.SetRisingDamageText(risingDamageText.value);
		aliveEntity.data.damageRecordProperty.SetIndependenceRisingDamageText(independenceRisingDamageText.value);
		m_flow.Call(then);
	}

	protected override void OnReset()
	{
		collider = null;
		base.OnReset();
	}
}
