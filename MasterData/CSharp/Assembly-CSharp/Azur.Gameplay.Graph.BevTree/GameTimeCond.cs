using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Common")]
[Name("检查当前时段(game time)", 0)]
[Description("检查当前时段是否满足条件")]
public class GameTimeCond : BaseConditionTask
{
	[SerializeField]
	public ETimePeriod tarTime;

	protected override bool OnCondition()
	{
		ETimePeriod curPeriod = GameTime.GetCurPeriod();
		return (tarTime & curPeriod) != 0;
	}
}
