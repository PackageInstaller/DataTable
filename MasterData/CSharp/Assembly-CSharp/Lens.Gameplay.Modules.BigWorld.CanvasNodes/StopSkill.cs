using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("正在打断当前正在施放的技能，只会返回成功。")]
[Name("打断当前技能", 0)]
[Icon("Interrupt", false, "")]
public class StopSkill : ActionTask
{
	protected override void OnExecute()
	{
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		entity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		EndAction();
	}
}
