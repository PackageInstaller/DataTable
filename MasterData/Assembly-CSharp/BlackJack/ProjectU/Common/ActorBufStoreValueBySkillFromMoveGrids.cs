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

	public ActorBufStoreValue _0024NmC()
	{
		return m_bufStoreValue;
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufStoreValueBySkillFromMoveGrids actorBufStoreValueBySkillFromMoveGrids)
		{
			m_bufStoreValue._0024Ys(actorBufStoreValueBySkillFromMoveGrids._0024NmC());
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024mS();
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		base._0024CKC(_1);
		_0024LS();
	}

	protected int _0024lS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024LS()
	{
		ActorBufBase actorBufBase = m_owner._0024mgC(_0024lS());
		if (actorBufBase != null)
		{
			m_owner._0024rab(m_owner, actorBufBase, _0024NmC());
		}
	}

	protected void _0024mS()
	{
		if (m_srcActorChar != null)
		{
			int moveGrid = m_srcActorChar._0024EjC();
			MoveGrid = moveGrid;
		}
	}
}
