using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSkillAngerSlotStatus : ActorBufActiveCondBase
{
	private int _0024gh;

	private int _0024Gh;

	private int _0024hh;

	public ActorBufActiveCondSkillAngerSlotStatus(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024gh = _1.CondParam1;
		_0024Gh = _1.CondParam2;
		_0024hh = _1.CondParam3;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		IBattleActorCompOwner battleActorCompOwner = _1._0024al();
		if (_0024Gh == 1 && battleActorCompOwner._0024UsC()._0024yhC(_0024gh) >= _0024hh)
		{
			return true;
		}
		return false;
	}
}
