using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 是否有大小龙可以击杀", 0)]
[Category("行为树/Bot")]
public class BTAT_HasDragonCanFight : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		return LevelUtils.HasDragonCanFight(Context.AttachedEntityWorld);
	}
}
