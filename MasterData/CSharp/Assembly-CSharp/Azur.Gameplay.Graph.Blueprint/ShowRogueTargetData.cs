using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示目标内容(肉鸽)", 0)]
[Category("世界/肉鸽")]
[Description("肉鸽内目标显示内容")]
public class ShowRogueTargetData : WorldFlowNode
{
	[Name("语言包Key", 0)]
	public BBParameter<string> languageKey;

	[Name("条件内容", 0)]
	public BBParameter<string> conditionStr;

	[Name("目标类型", 0)]
	public BBParameter<EChallengeType> targetType;

	[Name("目标索引", 0)]
	public BBParameter<int> index;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (languageKey == null)
			{
				o.Call(f);
			}
			else
			{
				_ = conditionStr;
				o.Call(f);
			}
		});
	}
}
