using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;
using ProjectU.LogicComp.Comp.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChasm : GamePlayerCompChasmBase, IGamePlayerCompChasm, IGamePlayerCompChasmBase, IGamePlayerComp, IGamePlayerChasmBase, IGamePlayerChasm
{
	private GlobalEventOfChasm _0024Rdb;

	public GamePlayerCompChasm(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Rdb = null;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public IGlobalEventOfChasm _0024yvd()
	{
		return _0024Rdb;
	}

	public void _0024Yvd(ProChasmInfo p1)
	{
		if (p1 == null)
		{
			_0024Rdb = null;
			return;
		}
		if (_0024Rdb == null)
		{
			_0024Rdb = new GlobalEventOfChasm();
		}
		_0024Rdb.UpdateGlobalEventOfChasm(p1);
	}

	public void _0024zvd(ProChasmInfo p1)
	{
		if (_0024Rdb == null)
		{
			_0024Rdb = new GlobalEventOfChasm();
		}
		_0024Rdb.UpdateGlobalEventOfChasm(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _0024Rdb._0024gId()));
	}

	public override IEnumerable<int> _0024Zvd()
	{
		if (_0024Rdb != null)
		{
			return _0024Rdb._0024eId();
		}
		return EnumerableEmptyRefs.EmptyChasmGlobalEffectList;
	}

	public override void _0024aVd(int p1, int p2, bool p3, DateTime p4)
	{
		if (_0024Rdb != null && _0024Rdb._0024gId() == p1)
		{
			_0024Rdb._0024bId(p2)?._0024vid(p3, p4);
		}
		base._0024aVd(p1, p2, p3, p4);
	}

	public override void _0024AVd(ProChasmInfo p1)
	{
		if (_0024Rdb == null)
		{
			_0024Rdb = new GlobalEventOfChasm();
		}
		_0024Rdb.UpdateGlobalEventOfChasm(p1);
		base._0024AVd(p1);
	}

	public override bool _0024bVd()
	{
		if (_0024Rdb != null)
		{
			DateTime p = m_compBasicCtxBase._0024PUd();
			return _0024Rdb._0024fId(p);
		}
		return false;
	}
}
