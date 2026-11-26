using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("设置是否允许使用召唤")]
[Name("设置是否允许使用召唤", 0)]
public class SetKiBoSummonEnable : ActionTask
{
	public bool enable;

	protected override void OnExecute()
	{
		KiboDuelAPI.SetSummonEnable(enable);
		EndAction(success: true);
	}
}
