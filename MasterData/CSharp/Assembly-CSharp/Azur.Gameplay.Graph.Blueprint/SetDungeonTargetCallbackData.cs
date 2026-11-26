using Azur.Gameplay.Dungeon;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.ScreenGuide;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置副本目标", 0)]
[Category("世界/副本")]
[Description("设置副本目标，带完成回调")]
public class SetDungeonTargetCallbackData : WorldFlowNode
{
	[Name("目标索引", 0)]
	public BBParameter<int> index;

	[Name("语言包Key", 0)]
	public BBParameter<string> languageKey;

	[Name("条件内容", 0)]
	public BBParameter<string> conditionStr;

	[Name("目标类型", 0)]
	public BBParameter<EChallengeType> targetType;

	[Name("图标类型,默认0蓝色,1黄色", 0)]
	public BBParameter<int> iconType = new BBParameter<int>(0);

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow flow)
	{
		status = Status.Running;
		if (languageKey == null || string.IsNullOrEmpty(languageKey.value))
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		if (conditionStr == null || string.IsNullOrEmpty(conditionStr.value))
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager();
		if (dungeonPlayingManager == null)
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		IDungeonComponent component = dungeonPlayingManager.GetComponent(EDungeonComponentType.DungeonTarget);
		if (component == null)
		{
			status = Status.Failure;
			m_FailOutput.Call(flow);
			return;
		}
		m_Flow = flow;
		DungeonTargetSetData dungeonTargetSetData = ClassManager.Get<DungeonTargetSetData>();
		dungeonTargetSetData.groupType = targetType.GetValue();
		dungeonTargetSetData.index = index.GetValue();
		dungeonTargetSetData.languageKey = languageKey.GetValue();
		dungeonTargetSetData.condition = conditionStr.GetValue();
		dungeonTargetSetData.callback = OnSuccessCallBack;
		dungeonTargetSetData.guideIconType = (EGuideIconType)iconType.GetValue();
		component.Refresh(dungeonTargetSetData);
		ClassManager.Free(dungeonTargetSetData);
	}

	private void OnSuccessCallBack(int idx, bool isSuccess)
	{
		if (isSuccess)
		{
			status = Status.Success;
			m_SuccessOutput.Call(m_Flow);
		}
	}
}
