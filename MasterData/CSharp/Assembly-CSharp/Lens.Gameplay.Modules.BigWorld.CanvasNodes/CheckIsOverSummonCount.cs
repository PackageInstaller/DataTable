using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检测当前场上奇波数量是否大于等于最大可召唤数量", 0)]
[Category("KiBo")]
public class CheckIsOverSummonCount : ConditionTask
{
	[Name("当前已召唤数量", 0)]
	public BBParameter<int> existCount;

	private float maxSummonCount;

	protected override string info => $"当前已召唤奇波数量大于等于当前奇波对战最大召唤数量{KiboDuelAPI.GetMaxSummonCount()}";

	protected override void OnEnable()
	{
		base.OnEnable();
		maxSummonCount = KiboDuelAPI.GetMaxSummonCount();
	}

	protected override bool OnCheck()
	{
		return (float)existCount.value >= maxSummonCount;
	}
}
