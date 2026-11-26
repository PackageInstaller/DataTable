using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("设置是否允许使用奇波技能")]
[Name("设置是否允许使用奇波技能", 0)]
public class SetKiBoSkillEnable : ActionTask
{
	public bool enable;

	protected override void OnExecute()
	{
		KiboDuelAPI.SetSkillEnable(enable);
		EndAction(success: true);
	}
}
