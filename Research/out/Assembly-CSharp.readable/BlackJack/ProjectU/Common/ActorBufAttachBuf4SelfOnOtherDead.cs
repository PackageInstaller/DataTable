using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnOtherDead : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnOtherDead(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024NlC(params object[] p1)
	{
		if (!(p1[0] is BattleActorChar battleActorChar) || battleActorChar == m_owner)
		{
			return false;
		}
		if (_0024dk() != -1 && Grid2D._0024gFb(battleActorChar._0024GGC(), m_owner._0024GGC()) > _0024dk())
		{
			return false;
		}
		if (_0024Dk() == 0 && !BattleTeamTypeRelationship._0024bYA(battleActorChar, m_owner))
		{
			return false;
		}
		if (_0024Dk() == 1 && BattleTeamTypeRelationship._0024bYA(battleActorChar, m_owner))
		{
			return false;
		}
		if (_0024ek() > 0 && !ActorBufTargetFilter._0024vx(m_owner, battleActorChar, _0024ek(), this))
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

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024LlC()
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
