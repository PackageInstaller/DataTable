using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查是否超时(KiBo)", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class CheckKiBoTimeOver : ConditionTask
{
	public BBParameter<int> limitTime;

	protected override string info => "检查是否超时";

	protected override bool OnCheck()
	{
		if (limitTime == null || limitTime.value == 0)
		{
			return false;
		}
		KiBoPVEProperty kiBoPveProperty = entity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty;
		if (!kiBoPveProperty.uiCountDownInit || kiBoPveProperty.battleTimeStamp < (float)limitTime.value || kiBoPveProperty.startTimeStamp == 0f)
		{
			return false;
		}
		return true;
	}
}
