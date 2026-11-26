using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取当前游戏时段")]
[Name("获取当前时段", 0)]
public class GetGameTimePeriod : CommonOneBaseAction
{
	[Name("缓存至", 0)]
	public BBParameter<ETimePeriod> timePeriod;

	protected override bool OnPlay()
	{
		timePeriod.value = GameTime.GetCurPeriod();
		return true;
	}
}
