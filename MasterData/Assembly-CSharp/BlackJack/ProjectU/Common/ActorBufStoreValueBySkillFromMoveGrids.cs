using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillFromMoveGrids(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufStoreValue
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

	public ActorBufStoreValue _0024rHC()
	{
		return m_bufStoreValue;
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufStoreValueBySkillFromMoveGrids actorBufStoreValueBySkillFromMoveGrids)
		{
			m_bufStoreValue._0024zs(actorBufStoreValueBySkillFromMoveGrids._0024rHC());
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024MS();
	}

	public override void _0024ggC(BattleActorChar _1)
	{
		base._0024ggC(_1);
		_0024mS();
	}

	protected int _0024LS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024mS()
	{
		ActorBufBase actorBufBase = m_owner._0024QBC(_0024LS());
		if (actorBufBase != null)
		{
			m_owner._0024Pab(m_owner, actorBufBase, _0024rHC());
		}
	}

	protected void _0024MS()
	{
		if (m_srcActorChar != null)
		{
			int moveGrid = m_srcActorChar._0024IEC();
			MoveGrid = moveGrid;
		}
	}
}
