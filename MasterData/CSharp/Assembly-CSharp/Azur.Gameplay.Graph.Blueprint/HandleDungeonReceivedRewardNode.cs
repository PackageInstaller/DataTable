using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作副本奖励道具信息收集组件", 0)]
[Category("世界/副本")]
[Description("开始/停止收集副本内获取的奖励信息")]
public class HandleDungeonReceivedRewardNode : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<bool> m_IsStart;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", OnFlowInput);
		m_IsStart = AddValueInput<bool>("Is Start", "IsStart");
	}

	private void OnFlowInput(Flow flow)
	{
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr?.GetDungeonPlayingManager();
		if (dungeonPlayingManager == null)
		{
			return;
		}
		bool flag = dungeonPlayingManager.TryGetComponent(EDungeonComponentType.DungeonReward, out var component);
		DungeonRewardComponent dungeonRewardComponent = component as DungeonRewardComponent;
		if (m_IsStart.value)
		{
			if (!flag)
			{
				dungeonRewardComponent = ClassManager.Get<DungeonRewardComponent>();
				dungeonRewardComponent.Init(null);
				dungeonPlayingManager.AddComponent(EDungeonComponentType.DungeonReward, dungeonRewardComponent);
			}
			else if (dungeonRewardComponent != null)
			{
				dungeonRewardComponent.StartCollectData();
			}
			else
			{
				MJLog.LogError("一个不正确type的dungeonComponent注册为 DungeonReward 组件！");
			}
		}
		else
		{
			dungeonRewardComponent?.Stop();
		}
	}

	protected override void OnStop()
	{
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr?.GetDungeonPlayingManager();
		if (dungeonPlayingManager != null)
		{
			dungeonPlayingManager.TryGetComponent(EDungeonComponentType.DungeonReward, out var component);
			(component as DungeonRewardComponent)?.Stop();
		}
	}
}
