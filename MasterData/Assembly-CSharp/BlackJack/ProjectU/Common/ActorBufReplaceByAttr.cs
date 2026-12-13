using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceByAttr : ActorBufTriggerable
{
	public ActorBufReplaceByAttr(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		return true;
	}

	protected override void _0024LFC()
	{
		m_owner._0024SEC();
		m_owner._0024oab(m_owner, true);
		Grid2D grid2D = m_owner._0024pbC();
		int num = ((_0024yr() != 0) ? _0024yr() : m_owner.GetHpPercent());
		bool flag = _0024El()._0024bAd(_0024xr(), m_owner._0024fbC(), num, (int)m_owner._0024kbC(), m_owner._0024JbC(), grid2D.m_x, grid2D.m_y, null, out var , out var _2);
		if (!flag)
		{
			DebugUtility._0024Pdb("ActorBufReplaceByAttr::OnTriggerAction SummonActor fail errCode:{0}", _2);
		}
		else
		{
			._0024IaC();
		}
		if (flag)
		{
			_0024El()._0024bab();
			_0024El()._0024Nab(m_owner, , _0024Xr());
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove( as BattleActorChar);
			_0024El()._0024pAd(battleEventOnActorMove);
		}
		_0024El()._0024JAd();
		_0024El()._0024bab();
	}

	protected int _0024xr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Xr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024yr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
