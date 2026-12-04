using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 正在打大小龙", 0)]
[Category("行为树/Bot")]
public class BTAT_IsFightingDragon : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		return LevelUtils.IsFightingDragon(Context.AttachedEntityWorld);
	}
}
