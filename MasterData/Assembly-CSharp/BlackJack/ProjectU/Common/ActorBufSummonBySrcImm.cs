using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonBySrcImm : ActorBufSummonImm
{
	public ActorBufSummonBySrcImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override BattleActorChar _0024aNC()
	{
		BattleActorChar battleActorChar = _0024bl();
		if (battleActorChar != null)
		{
			return battleActorChar;
		}
		DebugUtility._0024WDb("ActorBufSummonBySrcImm srcActor is null, bufId:{0}, ownerActorId:{1}", _0024wK(), m_owner._0024wgC());
		return m_owner;
	}
}
