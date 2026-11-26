using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("修改人物坐骑状态")]
[Name("修改人物坐骑状态", 0)]
public class SetPlayerMountStatus : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	[Name("(get)进战坐骑状态", 0)]
	public BBParameter<int> boardMountStatus;

	protected override string info => "修改人物坐骑状态";

	protected override void OnExecute()
	{
		if (boardMountStatus != null && !boardMountStatus.isNull)
		{
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = boardMountStatus.value;
			ExternalManager.DispatchEvent(EExternalEventType.OperatePlayerMountStatus, e);
			e.Free();
			if (boardMountStatus.value == 0)
			{
				EndAction();
			}
			else if (boardMountStatus.value == 1)
			{
				AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
				if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerInMountStatus() && !AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
				{
					AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
				}
			}
			else if (boardMountStatus.value == 2)
			{
				AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
				AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
			}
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
