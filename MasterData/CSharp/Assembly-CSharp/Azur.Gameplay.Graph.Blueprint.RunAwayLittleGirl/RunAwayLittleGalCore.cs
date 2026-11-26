using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.RunAwayLittleGirl;

[Icon("Running", false, "")]
[Color("FFB6C1")]
[Name("冲刺闪避 核心", 0)]
[Category("世界/玩法")]
[Description("冲刺闪避 核心")]
public class RunAwayLittleGalCore : WorldUpdatableFlowNode
{
	[Name("功能选择", 0)]
	[GatherPortsCallback]
	public RunAwayLittleGirlFuncEnum funcEnum;

	public BBParameter<RunAwayLittleGalMain> center;

	public BBParameter<string> entityTag;

	protected override void RegisterPorts()
	{
		switch (funcEnum)
		{
		case RunAwayLittleGirlFuncEnum.InitGame:
			AddFlowInput("玩法初始化", GameInit);
			break;
		case RunAwayLittleGirlFuncEnum.QuitGame:
			AddFlowInput("退出玩法", QuitGame);
			break;
		case RunAwayLittleGirlFuncEnum.SwitchCamera:
			AddFlowInput("切相机", SwitchCamera);
			break;
		case RunAwayLittleGirlFuncEnum.ExitCamera:
			AddFlowInput("恢复相机", ExitCamera);
			break;
		case RunAwayLittleGirlFuncEnum.BeginCast:
			AddFlowInput("开始释放冰锥", StartCasting);
			break;
		}
	}

	private void SwitchCamera(Flow flow)
	{
		center.value.CreateCamera();
	}

	private void ExitCamera(Flow flow)
	{
		center.value.QuitCamera();
	}

	private void GameInit(Flow flow)
	{
		if (!(graph.graphTarget is PlayableUnit playableUnit))
		{
			MJLog.LogError("玩法对象未生成", ELogModule.Playable);
		}
		else if (center?.value == null)
		{
			MJLog.LogError("玩法数据未正确初始化", ELogModule.Playable);
		}
		else
		{
			center.value.InitConfig(playableUnit, entityTag.value);
		}
	}

	private void StartCasting(Flow flow)
	{
		StartUpdateRunning();
	}

	private void QuitGame(Flow flow)
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		center.value.Update(deltaTime);
	}
}
