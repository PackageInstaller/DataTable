using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 目标血量挑战条目", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 目标血量挑战条目")]
public class ChallengeTargetHPNode : WorldFlowNode
{
	[Name("血量显示类型", 0)]
	public ChallengeItemHp.EHpShowMode showMode;

	[Name("words配表Key", 0)]
	public BBParameter<string> StringKey;

	[Name("最大血量", 0)]
	public BBParameter<int> maxHpInput;

	[Name("起始血量", 0)]
	public BBParameter<int> startHpInput;

	protected override void RegisterPorts()
	{
		AddValueOutput("挑战目标条目", GetData);
	}

	private IChallengeItemInitData GetData()
	{
		return new ChallengeItemHpInitData
		{
			itemType = EChallengeTargetItemType.TargetHp,
			Content = (TDWordsTable.GetData(StringKey.value).words?.value ?? StringKey.value),
			maxHp = maxHpInput.value,
			startHp = startHpInput.value
		};
	}
}
