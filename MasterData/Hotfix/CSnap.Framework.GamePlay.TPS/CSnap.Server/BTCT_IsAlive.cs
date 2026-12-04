using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判定是否存活", 0)]
[Category("行为树/Bot")]
public class BTCT_IsAlive : BT_ConditionTask
{
	private bool IsAlive;

	protected override bool OnCheck()
	{
		IsAlive = false;
		if (Context.OwnerEntity != null)
		{
			IsAlive = PawnUtil.IsAlive(Context.OwnerEntity);
		}
		return IsAlive;
	}
}
