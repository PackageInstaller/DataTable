using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.CrashedAirship;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("调查坠毁飞空艇 主模块", 0)]
[Category("世界/玩法")]
[Description("调查坠毁飞空艇玩法主模块：空气墙遣返、线索调查")]
public class CrashedAirshipNode : BasePlayableFlowNode
{
	[Name("起始点Tag", 0)]
	public BBParameter<string> tagStart;

	[Name("线索Tag", 0)]
	public BBParameter<string> tagClue;

	[Name("线索总数", 0)]
	public BBParameter<int> clueCount;

	[Name("存档名", 0)]
	public BBParameter<string> archiveName;

	[Name("扫描-交互ID", 0)]
	public BBParameter<int> interactId;

	[Name("扫描-交互按钮文本", 0)]
	public BBParameter<string> btnName;

	[Name("扫描-交互显示时长", 0)]
	public BBParameter<float> interactDuration;

	[Name("扫描-屏幕追踪UI-ID", 0)]
	public BBParameter<int> screenUiTipId;

	private FlowOutput m_OnInit;

	private FlowOutput m_OnStart;

	private FlowOutput m_OnInvestigate;

	private FlowOutput m_OnStop;

	private FlowOutput m_OnFinish;

	private FlowOutput m_OnReturnComplete;

	private CrashedAirship m_CrashedAirship;

	private int m_curInteractPoId;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始玩法", OnStartInput);
		AddFlowInput("成功调查线索", OnClueInput);
		m_OnInit = AddFlowOutput("初始化完成");
		m_OnStart = AddFlowOutput("开始玩法时");
		m_OnInvestigate = AddFlowOutput("交互线索时");
		AddValueOutput("交互线索子对象Id", () => m_curInteractPoId);
		AddValueOutput("玩法开始时线索数", () => m_CrashedAirship?.StartClueCount ?? 0);
		m_OnFinish = AddFlowOutput("玩法成功时");
		m_OnStop = AddFlowOutput("中止玩法时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("蓝图节点【{0}】:找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!Graph：[{1}]，GraphTarget:[{2}]", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("蓝图节点【{0}】:获取PlayableModuleComponent失败,无法添加玩法:[{1}]，Graph：[{2}]，GraphTarget:[{3}]。", GetType().Name, "CrashedAirship", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_CrashedAirship = component.AddPlayableModule<CrashedAirship>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_curInteractPoId = 0;
		m_CrashedAirship = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_CrashedAirship != null && (m_CrashedAirship.CurState == ECrashedAirshipState.None || m_CrashedAirship.CurState == ECrashedAirshipState.Finished))
		{
			CrashedAirshipCfgData initData = new CrashedAirshipCfgData
			{
				tagStart = tagStart.value,
				tagClue = tagClue.value,
				archiveName = archiveName.value,
				clueCount = clueCount.value,
				interactId = interactId.value,
				btnName = btnName.value,
				interactDuration = interactDuration.value,
				screenUiTipId = screenUiTipId.value,
				onInit = () =>
				{
					m_OnInit.Call(default);
				},
				onStart = () =>
				{
					m_OnStart.Call(default);
				},
				onInvestigate = OnInvestigate,
				onStop = () =>
				{
					m_OnStop.Call(default);
				},
				onFinish = () =>
				{
					m_OnFinish.Call(default);
				}
			};
			m_CrashedAirship.Init(initData);
		}
	}

	private void OnInvestigate(int id)
	{
		m_curInteractPoId = id;
		m_OnInvestigate.Call(default);
	}

	private void OnStartInput(Flow f)
	{
		m_CrashedAirship?.Start();
	}

	private void OnClueInput(Flow f)
	{
		m_CrashedAirship?.OnInvestigateClue();
	}
}
