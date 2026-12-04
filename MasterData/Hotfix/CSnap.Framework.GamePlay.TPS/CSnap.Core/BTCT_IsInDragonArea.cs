using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 是否在龙区", 0)]
[Category("行为树/Bot")]
public class BTCT_IsInDragonArea : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		return Context.OwnerEntity.HasTag(61);
	}
}
