using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("设置攻击目标", 0)]
[Category("行为树/目标")]
public class BTAT_SetCurrentTarget : BT_ActionTask
{
	public BBParameter<int> TargetID;

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetID.value);
		if (!PawnUtil.IsAlive(entity))
		{
			EndAction(success: false);
			return;
		}
		AIReplicationStateComponent aIReplicationStateComponent = Context.OwnerEntity.Get<AIReplicationStateComponent, Game>();
		if (aIReplicationStateComponent == null)
		{
			EndAction(success: false);
			return;
		}
		aIReplicationStateComponent.CurrentTargetEntityId = entity.ID;
		AICombatComponent aICombatComponent = Context.OwnerEntity.Get<AICombatComponent, Game>();
		if (aICombatComponent != null)
		{
			aICombatComponent.CurrentRoleTargetDirty = false;
		}
		EndAction(success: true);
	}
}
