using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("等待UI倒计时结束")]
[Name("等待UI倒计时结束", 0)]
public class DoWaitUICountDown : ActionTask
{
	private EntityHandle fieldEntity;

	protected override string info => "等待UI倒计时结束";

	protected override void OnExecute()
	{
		fieldEntity = entity;
		if (fieldEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.uiCountDownInit)
		{
			EndAction();
		}
		else
		{
			DriveManager.AddDrive(EExternalDrive.KiBoBattleUITimeOver, OnOver);
		}
	}

	private void OnOver(BaseDriveArgs baseDriveArgs)
	{
		_ = fieldEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.uiCountDownInit;
		EndAction();
		DriveManager.RemoveDrive(EExternalDrive.KiBoBattleUITimeOver, OnOver);
	}

	protected override void OnStop()
	{
		base.OnStop();
		DriveManager.RemoveDrive(EExternalDrive.KiBoBattleUITimeOver, OnOver);
	}
}
