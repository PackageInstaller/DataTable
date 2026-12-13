using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnOtherDead : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnOtherDead(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024qkC(params object[] _1)
	{
		if (!(_1[0] is BattleActorChar battleActorChar) || battleActorChar == m_owner)
		{
			return false;
		}
		if (_0024dk() != -1 && Grid2D._0024afb(battleActorChar._0024lFC(), m_owner._0024lFC()) > _0024dk())
		{
			return false;
		}
		if (_0024Dk() == 0 && !BattleTeamTypeRelationship._0024hyA(battleActorChar, m_owner))
		{
			return false;
		}
		if (_0024Dk() == 1 && BattleTeamTypeRelationship._0024hyA(battleActorChar, m_owner))
		{
			return false;
		}
		if (_0024ek() > 0 && !ActorBufTargetFilter._0024vT(m_owner, battleActorChar, _0024ek(), this))
		{
			return false;
		}
		return true;
	}

	protected int _0024dk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Dk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024ek()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}
}
