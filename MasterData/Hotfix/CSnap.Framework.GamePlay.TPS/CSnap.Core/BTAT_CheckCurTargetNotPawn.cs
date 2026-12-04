using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 检查当前战斗目标不是玩家", 0)]
[Category("行为树/Bot")]
public class BTAT_CheckCurTargetNotPawn : BT_ConditionTask
{
	public BBParameter<int> Target;

	protected override bool OnCheck()
	{
		if (Target.value == 0)
		{
			return true;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)Target.value);
		if (entity != null && PawnUtil.IsAlive(entity) && entity.HasTag(1001))
		{
			return false;
		}
		return true;
	}
}
