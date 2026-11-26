using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("设置奇波擂台模拟器结算最大分数")]
[Name("设置奇波擂台模拟器结算最大分数", 0)]
public class SetMaxKiBoScore : ActionTask
{
	public BBParameter<int> maxCount = 50;

	private string maxStr = "KIBO_DUEL_ARENA_MODE_TARGET_SCORE";

	protected override string info => "设置奇波擂台模拟器结算最大分数";

	protected override void OnExecute()
	{
		maxCount.value = TDGameTable.GetData(maxStr).intVal;
		EndAction();
	}
}
