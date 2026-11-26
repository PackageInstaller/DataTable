using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit 等待STP状态完毕", 0)]
[Description("等待STP状态完毕")]
public class UnitWaitSTPStateDone : UpdateBaseActionTask
{
	public BBParameter<bool> isInSTPState;

	protected override bool OnPlay()
	{
		if (isInSTPState == null)
		{
			return true;
		}
		if (!isInSTPState.value)
		{
			EndAction();
		}
		return true;
	}
}
