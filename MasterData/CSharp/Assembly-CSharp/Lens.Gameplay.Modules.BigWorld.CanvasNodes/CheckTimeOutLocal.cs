using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查是否超时(本地时间版)", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckTimeOutLocal : ConditionTask
{
	public BBParameter<float> startTimeStap;

	public BBParameter<int> limitTime;

	protected override string info => "检查是否超时（本地）";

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
		if (TimeManager.globalTime - startTimeStap.value < (float)limitTime.value)
		{
			return false;
		}
		return true;
	}
}
