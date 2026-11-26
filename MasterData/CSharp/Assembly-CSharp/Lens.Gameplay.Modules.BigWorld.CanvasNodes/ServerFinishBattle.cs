using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("战场结算数据发送")]
[Name("战场结算数据发送", 0)]
public class ServerFinishBattle : ActionTask
{
	[Name("结束方式", 0)]
	public EBattlerServerFinishType finishType;

	public BBParameter<int> boardFinishType;

	protected override string info => "战场结算数据发送";

	protected override void OnExecute()
	{
	}

	private void OnBattleServerActionEnd(BaseDriveArgs args)
	{
		boardFinishType.value = (int)finishType;
		EndAction();
		RemoveListen();
	}

	private void RemoveListen()
	{
		DriveManager.RemoveDrive(EExternalDrive.BattleServerActionEnd, OnBattleServerActionEnd);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
