using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断运动模式", 0)]
[Category("行为树/状态检测")]
[Description("判断AI是否在某个运动模式")]
public class BTCT_Gait : BT_ConditionTask
{
	[Name("运动模式", 0)]
	public AIGait Gait;

	protected override bool OnCheck()
	{
		MonsterMovementDataComponent component = Context.OwnerEntity.GetComponent<MonsterMovementDataComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return component.Gait == Gait;
	}
}
