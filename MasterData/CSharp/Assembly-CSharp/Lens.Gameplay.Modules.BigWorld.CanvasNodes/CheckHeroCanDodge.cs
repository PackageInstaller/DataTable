using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查Hero是否可以极限闪避", 0)]
[Description("检查Hero是否可以极限闪避 [不在区域内] [正在极限闪避时间] [无法闪避]都返回失败")]
public class CheckHeroCanDodge : ConditionTask
{
	public BBParameter<EntityWrap> Hero;

	protected override string info => "Hero是否可以极限闪避";

	protected override bool OnCheck()
	{
		if (!(Hero?.value.entity?.entity is HeroEntity heroEntity))
		{
			return false;
		}
		if (!heroEntity.data.IsInWitchTimeArea || heroEntity.data.InWitchTime)
		{
			return false;
		}
		return heroEntity.data.controlProperty.canDodge;
	}
}
