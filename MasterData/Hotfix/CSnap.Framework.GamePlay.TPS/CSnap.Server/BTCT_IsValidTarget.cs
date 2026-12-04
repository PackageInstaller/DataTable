using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot IsValidTarget", 0)]
[Category("行为树/Bot")]
public class BTCT_IsValidTarget : BT_ConditionTask
{
	public BBParameter<int> Target;

	protected override bool OnCheck()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)Target.value);
		if (entity != null && PawnUtil.IsAlive(entity))
		{
			if (entity.HasTag(1018) && entity.GetComponent<AIReplicationStateComponent, Game>().CurrentTargetEntityId == 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
