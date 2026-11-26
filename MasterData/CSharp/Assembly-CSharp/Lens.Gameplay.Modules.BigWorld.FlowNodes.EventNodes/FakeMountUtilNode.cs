using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("临时坐骑", 0)]
[Category("WorldNodes/Functions/PuzzleOperation")]
[Description("临时坐骑")]
public class FakeMountUtilNode : FlowNode
{
	private bool hasRun;

	[Name("坐骑Id", 0)]
	public BBParameter<int> m_MountId;

	[Name("跳过骑乘动画", 0)]
	public BBParameter<bool> m_Force = true;

	private FlowOutput m_Out;

	private bool m_HasRiddenLocalMount;

	protected override void RegisterPorts()
	{
		AddFlowInput("创建坐骑", OnInput);
		m_Out = AddFlowOutput("创建坐骑结束");
		AddFlowInput("上坐骑", OnRideOn);
		AddFlowInput("下坐骑", OnRideOff);
		AddFlowInput("销毁坐骑", (Flow f) =>
		{
			DestroyFakeMount();
		});
	}

	private void OnInput(Flow f)
	{
		LogMountState("Enter");
		if (!m_HasRiddenLocalMount)
		{
			hasRun = true;
			CreateFakeMount();
		}
	}

	private void OnRideOn(Flow f)
	{
		if (!m_HasRiddenLocalMount)
		{
			CreateFakeMount();
		}
	}

	private void OnRideOff(Flow f)
	{
		if (m_HasRiddenLocalMount)
		{
			LogMountState("RideOff");
			m_HasRiddenLocalMount = false;
			AzurWorld.mountMgr.LeaveLocalMount();
		}
	}

	private void CreateFakeMount()
	{
		if (!m_HasRiddenLocalMount)
		{
			LogMountState("RideRequested");
			AzurWorld.mountMgr.RideLocalMount(m_MountId.value, m_Force.value, LoadCallBack, WorldMapPlayerMountStatusType.WmpmstFly);
		}
	}

	private void LoadCallBack()
	{
		LogMountState("RideCallback");
		if (AzurWorld.mountMgr.IsLocalMount)
		{
			m_HasRiddenLocalMount = true;
		}
		m_Out.Call(default);
	}

	private void DestroyFakeMount()
	{
		if (m_HasRiddenLocalMount)
		{
			LogMountState("DestroyMount");
			m_HasRiddenLocalMount = false;
			AzurWorld.mountMgr.LeaveLocalMount(null, isForce: true);
		}
	}

	public override void OnGraphStoped()
	{
		if (hasRun)
		{
			LogMountState("GraphStopped");
			DestroyFakeMount();
			m_HasRiddenLocalMount = false;
			hasRun = false;
		}
	}

	public override void OnDestroy()
	{
		if (hasRun || m_HasRiddenLocalMount)
		{
			LogMountState("NodeDestroyed");
		}
		base.OnDestroy();
		DestroyFakeMount();
		m_HasRiddenLocalMount = false;
		hasRun = false;
	}

	private void LogMountState(string stage)
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
	}
}
