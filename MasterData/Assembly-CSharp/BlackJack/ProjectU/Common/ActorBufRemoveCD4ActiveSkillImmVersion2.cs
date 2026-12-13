using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillImmVersion2 : ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2
{
	public ActorBufRemoveCD4ActiveSkillImmVersion2(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}
}
