using Azur.Gameplay.SkipTip;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【玩法通用UI】显示帮助UI 跳过玩法", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("显示帮助UI(跳过玩法)")]
public class PlayableSkipTipsNode : BasePlayableFlowNode
{
	private EntityInput<EntityHandle> m_TargetEntity;

	private FlowOutput m_ComfirmOutput;

	private ValueInput<int> m_NeedCountTime;

	private ValueInput<int> m_CurrentCountTime;

	private FlowOutput m_Output;

	private bool m_HasOpenedUI;

	protected override void OnStart()
	{
		base.OnStart();
		m_HasOpenedUI = false;
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("检测是否需要打开帮助UI", OnCheckInput);
		AddFlowInput("强制打开帮助UI", OnForceInput);
		m_ComfirmOutput = AddFlowOutput("玩法需要帮助");
		m_NeedCountTime = AddValueInput<int>("触发帮助UI需要的次数");
		m_CurrentCountTime = AddValueInput<int>("当前操作次数");
		m_Output = AddFlowOutput("Out");
	}

	private void OnCheckInput(Flow flow)
	{
		if (m_CurrentCountTime.value >= m_NeedCountTime.value)
		{
			DoOpenUI();
		}
	}

	private void OnForceInput(Flow f)
	{
		DoOpenUI();
	}

	private void DoOpenUI()
	{
		if (!m_HasOpenedUI)
		{
			m_HasOpenedUI = true;
			Playable?.AddComponent<PlayableSkipTipComponent>()?.SetVisible(visible: true);
			PlayableSkipTipUIOptions playableSkipTipUIOptions = ClassManager.Get<PlayableSkipTipUIOptions>();
			playableSkipTipUIOptions.OnConfirm = DoComfirmLogic;
			playableSkipTipUIOptions.OnCancel = null;
			Playable?.AddComponent<PlayableSkipTipComponent>()?.ShowSkipTip(playableSkipTipUIOptions);
		}
	}

	private void SetUIVisible(bool visible)
	{
		Playable?.GetComponent<PlayableSkipTipComponent>()?.SetVisible(visible);
	}

	private void DoComfirmLogic()
	{
		m_ComfirmOutput.Call(default);
	}
}
