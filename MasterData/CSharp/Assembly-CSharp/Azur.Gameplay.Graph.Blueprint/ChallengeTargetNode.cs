using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 数量挑战", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 数量挑战")]
public class ChallengeTargetNode : WorldFlowNode
{
	[Name("words配表Key", 0)]
	public BBParameter<string> StringKey;

	[Name("需满足数量", 0)]
	public BBParameter<int> MaxNum;

	[Name("起始数量", 0)]
	public BBParameter<int> StartNum;

	[Name("显示组", 0)]
	public BBParameter<EItemGroup> itemGroup;

	protected override void RegisterPorts()
	{
		AddValueOutput("挑战目标条目", GetValue);
	}

	private IChallengeItemInitData GetValue()
	{
		TDWords data = TDWordsTable.GetData(StringKey.value);
		string content = ((data != null) ? data.words.value : StringKey.value);
		return new ChallengeItemCounterInitData
		{
			Content = content,
			MaxNum = MaxNum.value,
			StartNum = StartNum.value,
			itemGroup = (itemGroup?.value ?? EItemGroup.Main)
		};
	}
}
