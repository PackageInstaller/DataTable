using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Common")]
[Name("检查是否CoolDown", 0)]
[Description("检查是否CoolDown，并更新下一次检查时间")]
public class CheckCoolDownReady : BaseConditionTask
{
	public BBParameter<float> nextCheckTime;

	public BBParameter<float> coolDownDuration;

	protected override bool OnCondition()
	{
		float globalTime = TimeManager.globalTime;
		bool flag = globalTime >= nextCheckTime.value;
		if (flag)
		{
			nextCheckTime = globalTime + coolDownDuration.value;
		}
		return flag;
	}
}
