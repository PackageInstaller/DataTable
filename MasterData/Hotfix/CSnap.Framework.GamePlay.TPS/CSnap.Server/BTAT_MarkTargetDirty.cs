using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("标记更新当前[Role]目标（不会立刻更新）", 0)]
[Category("行为树/目标_角色")]
public class BTAT_MarkTargetDirty : BT_ActionTask
{
	public BBParameter<ESelectRoleDirtyType> ESelectTypeParameter;

	protected override void OnExecute()
	{
		AICombatUtility.MarkCurrentRoleTarget(Context.AttachedEntityWorld, ESelectTypeParameter.value, Context.OwnerEntity.ID);
		EndAction(success: true);
	}
}
