using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检查玩家坐骑状态", 0)]
[Category("WorldCommon/Variables/GetData")]
[Description("检查当前玩家主控是否在坐骑上,以及是否是飞行坐骑")]
public class CheckMountState : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("isOnMount", IsOnMount);
		AddValueOutput("isFlyMount", IsFlyMount);
	}

	private bool IsOnMount()
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null && AzurWorld.playerMgr.myPlayerData.isMountMainControl)
		{
			return true;
		}
		return false;
	}

	private bool IsFlyMount()
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null && AzurWorld.playerMgr.myPlayerData.isMountMainControl && MountUtil.CheckCanMountSwitchToStatusByConfigId(AzurWorld.mountMgr.GetRideMountConfigId(), WorldMapPlayerMountStatusType.WmpmstFly))
		{
			return true;
		}
		return false;
	}
}
