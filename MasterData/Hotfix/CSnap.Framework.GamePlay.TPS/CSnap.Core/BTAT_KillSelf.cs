using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("销毁自身", 0)]
[Category("行为树/目标")]
public class BTAT_KillSelf : BT_ActionTask
{
	protected override void OnExecute()
	{
		PawnUtil.GetCombatActor(Context.OwnerEntity).KillActorImmediately(new EntityDeathBroadData
		{
			DeadEntityId = Context.OwnerEntity.ID,
			KillerEntityId = Context.OwnerEntity.ID,
			DeathType = EntityDeathType.SilentRemove,
			withoutDrop = true,
			withoutProgress = true
		});
		EndAction(success: true);
	}
}
