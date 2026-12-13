using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonBySrcImm : ActorBufSummonImm
{
	public ActorBufSummonBySrcImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override BattleActorChar _0024giC()
	{
		BattleActorChar battleActorChar = _0024bl();
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		DebugUtility._0024Pdb("ActorBufSummonBySrcImm srcActor is null, bufId:{0}, ownerActorId:{1}", _0024wK(), m_owner._0024EbC());
		return m_owner;
	}
}
