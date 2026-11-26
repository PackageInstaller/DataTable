using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建序章临时编队人物")]
[Name("创建序章临时编队人物", 0)]
public class CreateInterimTeam : ActionTask
{
	protected override string info => "创建序章临时编队人物";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		DriveManager.AddDrive(EExternalDrive.CreateTeamEnd, CreateTeamEnd);
		ExternalManager.DispatchEvent(EExternalEventType.CreateInterimTeam);
	}

	private void CreateTeamEnd(BaseDriveArgs _args)
	{
		EndAction();
		RemoveEvent();
	}

	private void RemoveEvent()
	{
		DriveManager.RemoveDrive(EExternalDrive.CreateTeamEnd, CreateTeamEnd);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
