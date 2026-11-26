using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.UfoCircle;

[Icon("Route", false, "")]
[Color("FFB6C1")]
[Name("麦田怪圈 核心", 0)]
[Category("世界/玩法")]
[Description("麦田怪圈 核心")]
public class PlayableUfoCircleCore : WorldUpdatableFlowNode
{
	public BBParameter<UfoCircleMain> ufoCircleMain;

	[Name("功能选择", 0)]
	[GatherPortsCallback]
	public UfoCircleCoreFuncEnum funcEnum;

	private ValueInput<List<int>> m_PointIds;

	private ValueInput<int> m_PointEntityId;

	private FlowOutput m_InitializedOutput;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_QuitOutput;

	private Flow m_SuccessFlow;

	protected override void RegisterPorts()
	{
		switch (funcEnum)
		{
		case UfoCircleCoreFuncEnum.GameStart:
			AddFlowInput("玩法开始", OnGameStart);
			m_PointIds = AddValueInput<List<int>>("玩法开始 - 子对象列表");
			m_SuccessOutput = AddFlowOutput("玩法成功");
			m_InitializedOutput = AddFlowOutput("初始化完成");
			break;
		case UfoCircleCoreFuncEnum.PointInteract:
			AddFlowInput("星点交互", OnPointInteract);
			m_PointEntityId = AddValueInput<int>("星点交互 - Entity ID");
			break;
		case UfoCircleCoreFuncEnum.GameEnd:
			AddFlowInput("玩法结束", OnGameEnd);
			m_QuitOutput = AddFlowOutput("out");
			break;
		case UfoCircleCoreFuncEnum.CreateTempLine:
			AddFlowInput("创建临时星线", CreateTempLine);
			break;
		case UfoCircleCoreFuncEnum.DestroyTempLine:
			AddFlowInput("销毁临时星线", DestroyTempLine);
			break;
		}
	}

	private void OnGameStart(Flow flow)
	{
		if (!(graph.graphTarget is PlayableUnit playableUnit))
		{
			MJLog.LogError("玩法对象未生成");
			return;
		}
		ufoCircleMain.value.InitConfig(playableUnit, m_PointIds.value);
		m_InitializedOutput.Call(flow);
		m_SuccessFlow = flow;
		ufoCircleMain.value.SetCallback(OnSuccess);
		ufoCircleMain.value.RefreshAllPointInteract();
		StartUpdateRunning();
	}

	private void OnPointInteract(Flow flow)
	{
		ufoCircleMain.value.OnInteractPoint(m_PointEntityId.value);
	}

	protected override void OnUpdate(float deltaTime)
	{
		ufoCircleMain?.value?.Update();
	}

	protected override void OnStop()
	{
		ufoCircleMain?.value?.ExitGame();
	}

	private void OnSuccess()
	{
		m_SuccessOutput.Call(m_SuccessFlow);
	}

	private void OnGameEnd(Flow flow)
	{
		ufoCircleMain.value.ExitGame();
		m_QuitOutput.Call(flow);
	}

	private void CreateTempLine(Flow flow)
	{
		ufoCircleMain.value.CreateTempLine();
	}

	private void DestroyTempLine(Flow flow)
	{
		ufoCircleMain.value.DestroyTempLine();
	}
}
