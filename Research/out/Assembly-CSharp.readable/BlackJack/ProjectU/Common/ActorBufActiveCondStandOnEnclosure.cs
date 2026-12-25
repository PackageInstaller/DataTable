using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnEnclosure : ActorBufActiveCondBase
{
	private readonly int _0024mh;

	private readonly int _0024Mh;

	public ActorBufActiveCondStandOnEnclosure(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024mh = p1.CondParam1;
		_0024Mh = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = p1._0024El()._0024Yed();
		if (battleActorEnclosureBuf == null)
		{
			return false;
		}
		if (_0024Mh != 0 && battleActorEnclosureBuf.Config.ID != _0024Mh)
		{
			return false;
		}
		BattleActorChar battleActorChar = p1._0024al();
		if (_0024mh == 0)
		{
			return true;
		}
		if (_0024mh == 1)
		{
			return BattleTeamTypeRelationship._0024bYA(battleActorChar, battleActorEnclosureBuf);
		}
		if (_0024mh == 2)
		{
			return !BattleTeamTypeRelationship._0024bYA(battleActorChar, battleActorEnclosureBuf);
		}
		if (_0024mh == 3)
		{
			return battleActorChar == battleActorEnclosureBuf.Master;
		}
		return false;
	}
}
