using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSkillAngerSlotStatus : ActorBufActiveCondBase
{
	private int _0024gh;

	private int _0024Gh;

	private int _0024hh;

	public ActorBufActiveCondSkillAngerSlotStatus(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024gh = p1.CondParam1;
		_0024Gh = p1.CondParam2;
		_0024hh = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		IBattleActorCompOwner battleActorCompOwner = p1._0024al();
		if (_0024Gh == 1 && battleActorCompOwner._0024ttC()._0024uiC(_0024gh) >= _0024hh)
		{
			return true;
		}
		return false;
	}
}
