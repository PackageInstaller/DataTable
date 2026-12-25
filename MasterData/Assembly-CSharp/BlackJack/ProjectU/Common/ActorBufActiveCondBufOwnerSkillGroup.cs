using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufOwnerSkillGroup : ActorBufActiveCondBase
{
	private readonly SkillGroup _0024Xg;

	public ActorBufActiveCondBufOwnerSkillGroup(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Xg = (SkillGroup)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (!battleActorChar._0024BhC())
		{
			return false;
		}
		return battleActorChar._0024ChC()?._0024vCA(_0024Xg) ?? false;
	}
}
