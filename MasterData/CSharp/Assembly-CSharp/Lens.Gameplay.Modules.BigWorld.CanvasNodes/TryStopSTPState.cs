using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("WorldUnit")]
[Name("WorldUnit 尝试退出STP", 0)]
[Description("尝试退出STP")]
public class TryStopSTPState : ActionTask
{
	protected override void OnExecute()
	{
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc))
		{
			EndAction();
			return;
		}
		worldNpc.TryStopSTPState();
		EndAction();
	}
}
