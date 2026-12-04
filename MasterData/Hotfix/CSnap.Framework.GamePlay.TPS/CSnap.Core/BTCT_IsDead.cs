using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 是否死亡", 0)]
[Category("行为树/Bot")]
public class BTCT_IsDead : BT_ConditionTask
{
	public bool Self;

	public BBParameter<int> EntityId;

	protected override bool OnCheck()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		Entity entity = null;
		entity = ((!Self) ? attachedEntityWorld.GetEntity((uint)EntityId.value) : Context.OwnerEntity);
		if (entity != null)
		{
			return PawnUtil.IsDead(entity);
		}
		return true;
	}
}
