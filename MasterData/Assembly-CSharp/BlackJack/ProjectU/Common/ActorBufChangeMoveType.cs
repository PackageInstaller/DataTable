using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeMoveType : ActorBufBase
{
	public ActorBufChangeMoveType(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected MoveType _0024om()
	{
		return (MoveType)m_confInfo.FuncParams.get_Item(0);
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_1._0024Cj(_0024om());
		_0024Om();
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		m_owner._0024Cj(null);
		_0024Om();
	}

	private void _0024Om()
	{
		BattleGrid battleGrid = m_owner._0024WbC();
		if (!m_owner._0024NI(battleGrid))
		{
			BattleGrid battleGrid2 = m_owner._0024dj(battleGrid._0024dH());
			BattlePassiveMoveHelper._0024Zcb(_0024El(), m_owner, battleGrid2, false, false);
		}
	}
}
