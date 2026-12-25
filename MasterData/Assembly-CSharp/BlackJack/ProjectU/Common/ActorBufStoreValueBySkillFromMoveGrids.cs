using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillFromMoveGrids(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	public int MoveGrid
	{
		get
		{
			return m_bufStoreValue.m_storeValue1;
		}
		private set
		{
			m_bufStoreValue.m_storeValue1 = value;
		}
	}

	public ActorBufStoreValue _0024lnC()
	{
		return m_bufStoreValue;
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufStoreValueBySkillFromMoveGrids actorBufStoreValueBySkillFromMoveGrids)
		{
			m_bufStoreValue._0024Zs(actorBufStoreValueBySkillFromMoveGrids._0024lnC());
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024nS();
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		base._0024aLC(p1);
		_0024MS();
	}

	protected int _0024mS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024MS()
	{
		ActorBufBase actorBufBase = m_owner._0024ihC(_0024mS());
		if (actorBufBase != null)
		{
			m_owner._0024VAb(m_owner, actorBufBase, _0024lnC());
		}
	}

	protected void _0024nS()
	{
		if (m_srcActorChar != null)
		{
			int moveGrid = m_srcActorChar._0024AkC();
			MoveGrid = moveGrid;
		}
	}
}
