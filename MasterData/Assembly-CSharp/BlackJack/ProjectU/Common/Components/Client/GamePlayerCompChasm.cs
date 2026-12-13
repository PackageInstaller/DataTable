using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;
using ProjectU.LogicComp.Comp.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChasm : GamePlayerCompChasmBase, IGamePlayerCompChasm, IGamePlayerCompChasmBase, IGamePlayerComp, IGamePlayerChasmBase, IGamePlayerChasm
{
	private GlobalEventOfChasm _0024uCb;

	public GamePlayerCompChasm(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024uCb = null;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public IGlobalEventOfChasm _0024wud()
	{
		return _0024uCb;
	}

	public void _0024Wud(ProChasmInfo _1)
	{
		if (_1 == null)
		{
			_0024uCb = null;
			return;
		}
		if (_0024uCb == null)
		{
			_0024uCb = new GlobalEventOfChasm();
		}
		_0024uCb.UpdateGlobalEventOfChasm(_1);
	}

	public void _0024xud(ProChasmInfo _1)
	{
		if (_0024uCb == null)
		{
			_0024uCb = new GlobalEventOfChasm();
		}
		_0024uCb.UpdateGlobalEventOfChasm(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _0024uCb._0024eHd()));
	}

	public override IEnumerable<int> _0024Xud()
	{
		if (_0024uCb != null)
		{
			return _0024uCb._0024cHd();
		}
		return EnumerableEmptyRefs.EmptyChasmGlobalEffectList;
	}

	public override void _0024yud(int _1, int _1, bool _1, DateTime _1)
	{
		if (_0024uCb != null && _0024uCb._0024eHd() == _1)
		{
			_0024uCb._0024zhd(_1)?._0024thd(_1, _1);
		}
		base._0024yud(_1, _1, _1, _1);
	}

	public override void _0024Yud(ProChasmInfo _1)
	{
		if (_0024uCb == null)
		{
			_0024uCb = new GlobalEventOfChasm();
		}
		_0024uCb.UpdateGlobalEventOfChasm(_1);
		base._0024Yud(_1);
	}

	public override bool _0024zud()
	{
		if (_0024uCb != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			return _0024uCb._0024dHd(dateTime);
		}
		return false;
	}
}
