using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("触发AI状态进入", 0)]
[Category("行为树/技能")]
[Description("AI状态进入会触发已注册的监听PassiveSkill")]
public class BTAT_EnterAIState : BT_ActionTask
{
	[Name("AI状态", 0)]
	public EAISpecialState State;

	[Name("始终返回成功", 0)]
	public BBParameter<bool> ReturnSuccess = true;

	protected override void OnExecute()
	{
		bool success = AICombatUtility.EnterSpecialState(Context.AttachedEntityWorld, Context.OwnerEntity, Context.OwnerEntity.ID, Context.OwnerEntity.ID, null, (int)State);
		if (ReturnSuccess.value)
		{
			success = true;
		}
		EndAction(success);
	}
}
