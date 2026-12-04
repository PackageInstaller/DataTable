using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("强制进入Idle", 0)]
[Category("行为树/战斗")]
public class BTAT_ForceIdle : BT_ActionTask
{
	[Name("清除焦点和Aiming旋转模式", 0)]
	public bool Clear = true;

	protected override void OnExecute()
	{
		base.OnExecute();
		AICombatComponent component = Context.OwnerEntity.GetComponent<AICombatComponent, Game>();
		AIReplicationStateComponent component2 = Context.OwnerEntity.GetComponent<AIReplicationStateComponent, Game>();
		if (component == null || component2 == null)
		{
			EndAction(success: false);
			return;
		}
		if (Clear)
		{
			Context.Controller?.ClearFocus();
			Context.Controller?.SetRotationMode(AIRotationMode.Velocity);
		}
		AICombatUtility.ForceEnterIdle(Context.AttachedEntityWorld, component, component2);
		EndAction(success: true);
	}
}
