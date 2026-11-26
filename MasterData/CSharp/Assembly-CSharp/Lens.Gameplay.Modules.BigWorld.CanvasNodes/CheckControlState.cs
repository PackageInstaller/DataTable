using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("被控状态", 0)]
[Description("检查单位是否处于不可操作状态")]
public class CheckControlState : ConditionTask
{
	public enum ControlStateType
	{
		[InspectorName("任意控制")]
		ANY = 0,
		[InspectorName("不可移动")]
		CAN_NOT_MOVE = 1,
		[InspectorName("不可旋转")]
		CAN_NOT_ROTATION = 2,
		[InspectorName("不可使用技能")]
		CAN_NOT_SKILL = 4,
		[InspectorName("处于break状态")]
		IS_WEAK = 8
	}

	public ControlStateType stateType;

	[BlackboardOnly]
	[Name("目标", 0)]
	public BBParameter<EntityWrap> target;

	protected override string info => "被控不可操作";

	protected override bool OnCheck()
	{
		if (target == null || target.value.entity == null)
		{
			return false;
		}
		if (target.value.entity.entity.data is AliveData aliveData)
		{
			if (stateType == ControlStateType.ANY)
			{
				if (aliveData.controlProperty.canMove && aliveData.controlProperty.canRotate && aliveData.controlProperty.canSkill && !aliveData.controlProperty.inWeakState)
				{
					return aliveData.controlProperty.inLittleWeakState;
				}
				return true;
			}
			if ((stateType & ControlStateType.CAN_NOT_MOVE) != 0 && aliveData.controlProperty.canMove)
			{
				return false;
			}
			if ((stateType & ControlStateType.CAN_NOT_ROTATION) != 0 && aliveData.controlProperty.canRotate)
			{
				return false;
			}
			if ((stateType & ControlStateType.CAN_NOT_SKILL) != 0 && aliveData.controlProperty.canSkill)
			{
				return false;
			}
			if ((stateType & ControlStateType.IS_WEAK) != 0 && !aliveData.controlProperty.inWeakState && !aliveData.controlProperty.inLittleWeakState)
			{
				return false;
			}
		}
		return true;
	}
}
