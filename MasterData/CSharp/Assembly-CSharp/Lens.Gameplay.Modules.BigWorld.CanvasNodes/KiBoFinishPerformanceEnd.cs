using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo/KiBoPVE/Action")]
[Description("奇波战场结算表现结束")]
[Name("奇波战场结算表现结束", 0)]
public class KiBoFinishPerformanceEnd : ActionTask
{
	protected override string info => "奇波战场结算表现结束";

	protected override void OnExecute()
	{
		AliveEntity obj = EntityManager.ControllingHeroEntity.entity as AliveEntity;
		obj.data.controlProperty.SetCanMove(canMove: true);
		obj.data.controlProperty.SetCanRotate(canRotate: true);
		obj.data.controlProperty.SetCanAttack(canAttack: true);
		obj.data.controlProperty.SetCanSkill(canSkill: true);
		EndAction(success: true);
	}
}
