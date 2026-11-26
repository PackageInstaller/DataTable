using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FleeRun;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("逃离玩法 主模块", 0)]
[Category("世界/玩法/逃离玩法")]
[Description("逃离玩法 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class FleeRunNode : BasePlayableFlowNode
{
	[Name("Tag 数据", 0)]
	public BBParameter<FleeRunTagData> tagData;

	[Name("相机动画数据", 0)]
	public BBParameter<FleeRunCameraAnimData> cameraAnimData;

	[Name("镜头震动参数", 0)]
	public BBParameter<FleeRunCameraShakeData> cameraShakeData;

	[Name("玩法指示器数据", 0)]
	public BBParameter<PlayableIndicatorData> indicateData;

	[Name("默认Timeline名字", 0)]
	public BBParameter<string> defaultTimelineName;

	[Name("储藏室大门Timeline名字", 0)]
	public BBParameter<string> doorTimelineName;

	[Name("闸门打开状态名", 0)]
	public BBParameter<string> gateOpenState;

	[Name("闸门关闭中状态名", 0)]
	public BBParameter<string> gateClosingState;

	[Name("闸门打开中状态名", 0)]
	public BBParameter<string> gateOpeningState;

	[Name("大石环静止状态名", 0)]
	public BBParameter<string> rockRingIdleState;

	[Name("大石环旋转状态名", 0)]
	public BBParameter<string> rockRingRotateState;

	[Name("水面设置静止状态名", 0)]
	public BBParameter<string> waterResetIdleState;

	[Name("水面上升状态名", 0)]
	public BBParameter<string> waterUpState;

	[Name("落石击飞元素ID", 0)]
	public BBParameter<int> elementIdRockFallHit;

	[Name("音效名称数据", 0)]
	public BBParameter<FleeRunSFXData> sfxData;

	private FlowOutput m_OnExitEnter;

	private FlowOutput m_OnWaterUp;

	private FlowOutput m_OnFallInWater;

	private FleeRun m_FleeRun;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		m_OnExitEnter = AddFlowOutput("进入出口时");
		m_OnWaterUp = AddFlowOutput("水柱冲起时");
		m_OnFallInWater = AddFlowOutput("跌入水面时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("FleeRunNode OnStart Playable is null, graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("FleeRunNode OnStart PlayableModuleComponent is null, graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_FleeRun = component.AddPlayableModule<FleeRun>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_FleeRun = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_FleeRun != null && m_FleeRun.curState == FleeRun.EState.None)
		{
			m_FleeRun.Initialize(GetInitData());
			m_FleeRun.OnExitEnter += OnExitEnter;
			m_FleeRun.OnWaterUp += OnWaterUp;
			m_FleeRun.OnFallInWater += OnFallInWater;
		}
	}

	private FleeRunInitData GetInitData()
	{
		return new FleeRunInitData
		{
			tagData = tagData.value,
			cameraAnimData = cameraAnimData.value,
			cameraShakeData = cameraShakeData.value,
			indicatorData = indicateData.value,
			defaultTimelineName = defaultTimelineName.value,
			doorTimelineName = doorTimelineName.value,
			gateOpenState = gateOpenState.value,
			gateClosingState = gateClosingState.value,
			gateOpeningState = gateOpeningState.value,
			rockRingIdleState = rockRingIdleState.value,
			rockRingRotateState = rockRingRotateState.value,
			waterResetIdleState = waterResetIdleState.value,
			waterUpState = waterUpState.value,
			elementIdRockFallHit = elementIdRockFallHit.value,
			sfxData = sfxData.value
		};
	}

	private void OnExitEnter()
	{
		m_OnExitEnter.Call(Flow.New);
	}

	private void OnWaterUp()
	{
		m_OnWaterUp.Call(Flow.New);
	}

	private void OnFallInWater()
	{
		m_OnFallInWater.Call(Flow.New);
	}
}
