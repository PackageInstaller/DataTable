using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断战斗身份", 0)]
[Description("判断是否是某个身份，比如交战者")]
[Category("行为树/状态检测")]
public class BTCT_IsBattleRole : BT_ConditionTask
{
	[Name("战斗身份", 0)]
	public EAIBattleRole battleRole;

	public bool MatchAll = true;

	protected override bool OnCheck()
	{
		AIDispatchComponent component = Context.OwnerEntity.GetComponent<AIDispatchComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (!MatchAll)
		{
			return (battleRole & component.DispatchRole.CompleteBattleRole) != 0;
		}
		return (battleRole | component.DispatchRole.CompleteBattleRole) == battleRole;
	}
}
