using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("还原人物状态")]
[Name("还原人物状态", 0)]
public class RevertPlayer : ActionTask
{
	protected override string info => "还原人物状态";

	protected override void OnExecute()
	{
		DriveManager.AddDrive(EExternalDrive.RevertPlayerEnd, OnRevertPlayerEnd);
		ExternalManager.DispatchEvent(EExternalEventType.RevertPlayer);
	}

	private void OnRevertPlayerEnd(BaseDriveArgs args)
	{
		EndAction();
		RemoveEvent();
	}

	private void RemoveEvent()
	{
		DriveManager.RemoveDrive(EExternalDrive.RevertPlayerEnd, OnRevertPlayerEnd);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
