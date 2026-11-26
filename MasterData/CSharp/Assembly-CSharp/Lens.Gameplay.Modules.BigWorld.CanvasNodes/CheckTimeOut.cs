using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查是否超时(服务器时间版)", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckTimeOut : ConditionTask
{
	public BBParameter<float> startTimeStap;

	public BBParameter<int> limitTime;

	protected override string info => "检查是否超时";

	protected override bool OnCheck()
	{
		if (startTimeStap == null || startTimeStap.value == 0f)
		{
			return false;
		}
		if (limitTime == null || limitTime.value == 0)
		{
			return false;
		}
		if (TimeUtility.Now - (double)startTimeStap.value < (double)limitTime.value)
		{
			return false;
		}
		return true;
	}
}
