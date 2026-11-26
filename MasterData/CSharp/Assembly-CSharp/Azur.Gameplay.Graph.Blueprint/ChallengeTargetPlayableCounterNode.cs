using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 玩法数量挑战条目", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 玩法数量挑战条目")]
public class ChallengeTargetPlayableCounterNode : WorldFlowNode
{
	[Name("words配表Key", 0)]
	public BBParameter<string> StringKey;

	[Name("起始值", 0)]
	public BBParameter<int> startValueInput;

	[Name("目标值", 0)]
	public BBParameter<int> targetValueInput;

	[Name("到达目标值时显示失败", 0)]
	public BBParameter<bool> failWhenReachTarget;

	[Name("显示组", 0)]
	public BBParameter<EItemGroup> itemGroup;

	protected override void RegisterPorts()
	{
		AddValueOutput("挑战目标条目", GetData);
	}

	private IChallengeItemInitData GetData()
	{
		PlayableChallengeItemCounterInitData playableChallengeItemCounterInitData = ClassManager.Get<PlayableChallengeItemCounterInitData>();
		playableChallengeItemCounterInitData.itemType = EChallengeTargetItemType.PlayableCounter;
		playableChallengeItemCounterInitData.showMsgKey = StringKey.value;
		playableChallengeItemCounterInitData.startValue = startValueInput.value;
		playableChallengeItemCounterInitData.targetValue = targetValueInput.value;
		playableChallengeItemCounterInitData.failWhenReachTarget = failWhenReachTarget.value;
		playableChallengeItemCounterInitData.itemGroup = itemGroup.value;
		return playableChallengeItemCounterInitData;
	}
}
