using Azur.Gameplay.CommonCounter;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】控制玩法计数器", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("控制玩法计数器,增减值∈Z,初始化时默认显示UI")]
public class PlayableCounterNode : BasePlayableFlowNode
{
	[GatherPortsCallback]
	[Name("显示模式", 0)]
	public EPlayableCommonCounterMode modeSelect;

	[Name("当前值", 0)]
	public BBParameter<int> currentValue;

	[Name("目标值", 0)]
	public BBParameter<int> targetValue;

	[Name("历史最佳值", 0)]
	public BBParameter<int> bestHistoryValue;

	[Name("连击中断间隔(s)", 0)]
	public BBParameter<float> comboInterval;

	[Name("提示文字key", 0)]
	public BBParameter<string> tipKey;

	[Name("关联黑板值", 0)]
	public BBParameter<bool> bindBlackBoard;

	[Name("是否用新CounterUI", 0)]
	public BBParameter<bool> isNewCounterUI;

	private ValueInput<int> setValue;

	private ValueInput<int> deltaValue;

	private FlowInput m_Init;

	private FlowInput m_SetValue;

	private FlowInput m_AddOrSubstract;

	private FlowInput m_Reset;

	private FlowInput m_ShowInput;

	private FlowInput m_HideInput;

	private FlowOutput m_OnReachTarget;

	private FlowOutput m_OnComboStart;

	private FlowOutput m_OnComboEnd;

	private PlayableCounterComponent m_CounterComp;

	protected override void RegisterPorts()
	{
		m_Init = AddFlowInput("初始化", OnInitInput);
		m_SetValue = AddFlowInput("设置当前值", OnSetValueInput);
		setValue = AddValueInput<int>("设置当前值为");
		m_AddOrSubstract = AddFlowInput("增/减当前值", OnAddOrSubstractInput);
		deltaValue = AddValueInput<int>("增减值为");
		m_Reset = AddFlowInput("重置所有值", OnResetInput);
		m_ShowInput = AddFlowInput("显示UI", OnShowInput);
		m_HideInput = AddFlowInput("隐藏UI", OnHideInput);
		m_OnReachTarget = AddFlowOutput("达到目标值");
		m_OnComboStart = AddFlowOutput("连击开始");
		m_OnComboEnd = AddFlowOutput("连击中断");
	}

	protected override void OnStop()
	{
		m_CounterComp?.ResetCounter();
		m_CounterComp?.SetCounterUIVisible(visible: false);
		m_CounterComp?.UnregisterOnCounterReachTarget(OnCounterReachTarget);
		m_CounterComp?.UnregisterOnCounterComboStart(OnCounterComboStart);
		m_CounterComp?.UnregisterOnCounterComboEnd(OnCounterComboEnd);
		m_CounterComp = null;
	}

	private void OnInitInput(Flow f)
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return;
		}
		m_CounterComp = playable.GetComponent<PlayableCounterComponent>();
		if (m_CounterComp == null)
		{
			m_CounterComp = playable.AddComponent<PlayableCounterComponent>();
		}
		if (m_CounterComp != null)
		{
			InitCounter(m_CounterComp);
			m_CounterComp.SetCounterUIVisible(visible: true);
			if (m_OnReachTarget.isConnected)
			{
				m_CounterComp.RegisterOnCounterReachTarget(OnCounterReachTarget);
			}
			if (m_OnComboStart.isConnected)
			{
				m_CounterComp.RegisterOnCounterComboStart(OnCounterComboStart);
			}
			if (m_OnComboEnd.isConnected)
			{
				m_CounterComp.RegisterOnCounterComboEnd(OnCounterComboEnd);
			}
		}
	}

	private void InitCounter(PlayableCounterComponent comp)
	{
		string bindBlueprintParamName = null;
		BBParameter<bool> bBParameter = bindBlackBoard;
		if (bBParameter != null && bBParameter.value)
		{
			BBParameter<int> bBParameter2 = currentValue;
			if (bBParameter2 != null && bBParameter2.useBlackboard)
			{
				bindBlueprintParamName = currentValue.name;
			}
		}
		comp?.InitCounter(currentValue.value, targetValue.value, 0, 0, bestHistoryValue.value, modeSelect, comboInterval.value, tipKey.value, isNewCounterUI.value, bindBlueprintParamName);
	}

	private void OnSetValueInput(Flow f)
	{
		int counterValue = setValue?.value ?? 0;
		m_CounterComp?.SetCounterValue(counterValue);
	}

	private void OnAddOrSubstractInput(Flow f)
	{
		int delta = deltaValue?.value ?? 0;
		m_CounterComp?.AddOrSubstractCounter(delta);
	}

	private void OnResetInput(Flow f)
	{
		m_CounterComp?.ResetCounter();
	}

	private void OnShowInput(Flow f)
	{
		m_CounterComp?.SetCounterUIVisible(visible: true);
	}

	private void OnHideInput(Flow f)
	{
		m_CounterComp?.SetCounterUIVisible(visible: false);
	}

	private void OnCounterReachTarget()
	{
		m_OnReachTarget.Call(default);
	}

	private void OnCounterComboStart()
	{
		m_OnComboStart.Call(default);
	}

	private void OnCounterComboEnd()
	{
		m_OnComboEnd.Call(default);
	}
}
