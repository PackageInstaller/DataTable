using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnEnclosure : ActorBufActiveCondBase
{
	private readonly int _0024mh;

	private readonly int _0024Mh;

	public ActorBufActiveCondStandOnEnclosure(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024mh = _1.CondParam1;
		_0024Mh = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _1._0024El()._0024UYC();
		if (battleActorEnclosureBuf == null)
		{
			return false;
		}
		if (_0024Mh != 0 && battleActorEnclosureBuf.Config.ID != _0024Mh)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		if (_0024mh == 0)
		{
			return true;
		}
		if (_0024mh == 1)
		{
			return BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorEnclosureBuf);
		}
		if (_0024mh == 2)
		{
			return !BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorEnclosureBuf);
		}
		if (_0024mh == 3)
		{
			return battleActorChar == battleActorEnclosureBuf.Master;
		}
		return false;
	}
}
