using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeMoveType : ActorBufBase
{
	public ActorBufChangeMoveType(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected MoveType _0024om()
	{
		return (MoveType)m_confInfo.FuncParams.get_Item(0);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		p1._0024Cj(_0024om());
		_0024Om();
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		m_owner._0024Cj(null);
		_0024Om();
	}

	private void _0024Om()
	{
		BattleGrid battleGrid = m_owner._0024oGC();
		if (!m_owner._0024NI(battleGrid))
		{
			BattleGrid p = m_owner._0024dj(battleGrid._0024DH());
			BattlePassiveMoveHelper._0024gdb(_0024El(), m_owner, p, p4: false, p5: false);
		}
	}
}
