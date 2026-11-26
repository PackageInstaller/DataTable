using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Graph.BevTree;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("WorldUnit")]
[Name("WorldNpc 等待STPAction设置完成", 0)]
[Description("WorldNpc 等待STPAction设置完成")]
public class WaitActionListSet : CommonUpdateBaseAction
{
	public BBParameter<List<CommonActionDataBase>> stpActions;

	protected override bool OnPlay()
	{
		if (stpActions == null || stpActions.value == null)
		{
			return true;
		}
		OnEndPlay();
		return true;
	}
}
