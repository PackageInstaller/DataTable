using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("随机执行", 0)]
[Description("随机执行")]
public class RandomExecuteAction : HomeOneBaseAction
{
	[Name("是否执行", 0)]
	public BBParameter<bool> bWillExeCute;

	[Name("当前概率[仅显示]", 0)]
	public float randomProbability;

	[Name("发生概率", 0)]
	public float threshold = 0.5f;

	protected override bool OnPlay()
	{
		Random random = new Random();
		randomProbability = (float)random.NextDouble();
		bWillExeCute.SetValue(randomProbability >= threshold);
		return true;
	}
}
