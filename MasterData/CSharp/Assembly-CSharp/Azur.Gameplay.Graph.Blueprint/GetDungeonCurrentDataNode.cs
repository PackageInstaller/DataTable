using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取当前副本的数据", 0)]
[Category("世界/副本")]
[Description("获取当前")]
public class GetDungeonCurrentDataNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("当前场景id", GetCurrentDungeonSceneId);
		AddValueOutput("当前副本通关时间", GetCurrentDungeonEndTime);
		AddValueOutput("当前副本挑战完成星级", GetCurrentDungeonChallengeStarCount);
	}

	private int GetCurrentDungeonSceneId()
	{
		return AzurWorld.DungeonMgr.GetDungeonPlayingManager().GetDungeonPlaying().GetPlayingId();
	}

	private int GetCurrentDungeonEndTime()
	{
		if (AzurWorld.DungeonMgr.GetCurrentDungeonPlayingStatus() != CampaignSceneStatusType.CsstFinish)
		{
			return 0;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		_ = serverDungeonInfo.realStartTime;
		_ = serverDungeonInfo.startTime;
		return serverDungeonInfo.passTime;
	}

	private EDungeonChallengeStarAchievement GetCurrentDungeonChallengeStarCount()
	{
		if (AzurWorld.DungeonMgr.GetCurrentDungeonPlayingStatus() != CampaignSceneStatusType.CsstFinish)
		{
			return EDungeonChallengeStarAchievement.None;
		}
		return AzurWorld.DungeonMgr.GetServerDungeonInfo().star;
	}
}
