using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建编队人物")]
[Name("创建编队人物", 0)]
public class CreateTeam : ActionTask
{
	protected override string info => "创建编队人物";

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
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.CreateTeam, null);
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
