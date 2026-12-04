using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断站姿", 0)]
[Category("行为树/状态检测")]
public class BTCT_Stance : BT_ConditionTask
{
	[Name("站姿", 0)]
	public AIStance Stance;

	protected override bool OnCheck()
	{
		MonsterMovementDataComponent component = Context.OwnerEntity.GetComponent<MonsterMovementDataComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return component.Stance == Stance;
	}
}
