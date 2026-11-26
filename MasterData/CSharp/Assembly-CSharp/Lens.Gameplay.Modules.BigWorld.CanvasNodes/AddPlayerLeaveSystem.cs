using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据需求启动逃跑功能")]
[Name("根据需求启动逃跑功能", 0)]
public class AddPlayerLeaveSystem : ActionTask
{
	[Name("(get)是否可以逃离战斗", 0)]
	public BBParameter<bool> boardIsLeave;

	protected override string info => "根据需求启动逃跑功能";

	protected override void OnExecute()
	{
		if (boardIsLeave != null && !boardIsLeave.isNull && boardIsLeave.value)
		{
			entity.entity.Transmit(ETransmitType.StartCheckLeaveWall, null);
		}
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
