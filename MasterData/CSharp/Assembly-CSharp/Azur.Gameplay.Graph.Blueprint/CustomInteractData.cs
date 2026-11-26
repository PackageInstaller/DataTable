using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("交互数据", 0)]
[Category("世界/通用/entity")]
[Description("交互数据")]
public class CustomInteractData : WorldFlowNode
{
	[Name("交互ID", 0)]
	public BBParameter<int> interActId;

	[Name("按钮名称", 0)]
	public BBParameter<string> btnName;

	[Name("图标ICON", 0)]
	public BBParameter<string> Icon;

	[Name("交互距离", 0)]
	public BBParameter<float> range;

	[Name("动画", 0)]
	public BBParameter<bool> playAnim;

	[Name("参数覆盖", 0)]
	public BBParameter<List<List<string>>> overrideParams;

	protected override void RegisterPorts()
	{
		AddValueOutput("交互数据", () => GetInteractData());
	}

	private InteractData GetInteractData()
	{
		return new InteractData
		{
			id = interActId.value,
			btnName = btnName.value,
			btnIcon = Icon.value,
			range = range.value,
			overrideParams = overrideParams.value,
			playAnim = playAnim.value
		};
	}
}
