using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】控制计分板", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("控制计分板UI，分子(左)和分母(右)分别更新，带动画")]
public class PlayableScoreboardNode : BasePlayableFlowNode
{
	[Name("初始分子(左)", 0)]
	public BBParameter<int> initLeftValue = new BBParameter<int>(0);

	[Name("初始分母(右)", 0)]
	public BBParameter<int> initRightValue = new BBParameter<int>(0);

	private ValueInput<int> m_SetLeftValue;

	private ValueInput<int> m_SetRightValue;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", OnInit);
		AddFlowInput("隐藏UI", OnHide);
		AddFlowInput("设置当前值", OnSetLeft);
		m_SetLeftValue = AddValueInput<int>("当前值");
	}

	private void OnInit(Flow f)
	{
		Playable?.AddComponent<PlayableScoreboardComponent>()?.InitScoreboard(initLeftValue.value, initRightValue.value);
	}

	private void OnShow(Flow f)
	{
		SetUIVisible(visible: true);
	}

	private void OnHide(Flow f)
	{
		SetUIVisible(visible: false);
	}

	private void OnSetLeft(Flow f)
	{
		int value = m_SetLeftValue?.value ?? 0;
		Playable?.GetComponent<PlayableScoreboardComponent>()?.UpdateLeftValue(value);
	}

	private void OnSetRight(Flow f)
	{
		int value = m_SetRightValue?.value ?? 0;
		Playable?.GetComponent<PlayableScoreboardComponent>()?.UpdateRightValue(value);
	}

	private void SetUIVisible(bool visible)
	{
		Playable?.GetComponent<PlayableScoreboardComponent>()?.SetVisible(visible);
	}

	protected override void OnStop()
	{
		SetUIVisible(visible: false);
	}
}
