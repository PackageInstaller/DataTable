using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("忘记当前目标(立刻)", 0)]
[Category("行为树/目标")]
public class BTAT_ForgetTarget : BT_ActionTask
{
	[Name("当前目标Id", 0)]
	public BBParameter<int> CurrentTargetId;

	protected override void OnExecute()
	{
		AIPerceptionUtility.ForgetSourceNow(Context.AttachedEntityWorld, Context.OwnerEntity, (uint)CurrentTargetId.value);
		EndAction(success: true);
	}
}
