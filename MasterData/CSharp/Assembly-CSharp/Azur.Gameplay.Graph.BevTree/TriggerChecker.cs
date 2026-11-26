using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("自定义Trigger检测", 0)]
[Description("自定义Trigger检测")]
public class TriggerChecker : BaseConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	[Name("触发的Entity", 0)]
	public BBParameter<EntityWrap> checkTarget;

	[BlackboardOnly]
	[Name("触发器ID", 0)]
	public BBParameter<int> TriggerID;

	[Name("只触发一次", 0)]
	public bool onlyOnce = true;

	private bool hasTrigged;

	protected override bool OnCondition()
	{
		if (onlyOnce && hasTrigged)
		{
			return false;
		}
		if (checkTarget.value.entity != null)
		{
			hasTrigged = CreateTrigger.IsInRange(TriggerID.value, checkTarget.value.entity.entity);
			return hasTrigged;
		}
		return false;
	}
}
