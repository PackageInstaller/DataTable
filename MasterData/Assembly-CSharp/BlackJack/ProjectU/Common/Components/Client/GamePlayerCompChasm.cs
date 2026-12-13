using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;
using ProjectU.LogicComp.Comp.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChasm : GamePlayerCompChasmBase, IGamePlayerCompChasm, IGamePlayerCompChasmBase, IGamePlayerComp, IGamePlayerChasmBase, IGamePlayerChasm
{
	private GlobalEventOfChasm _0024YAb;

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
		_0024YAb = null;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public IGlobalEventOfChasm _0024sPd()
	{
		return _0024YAb;
	}

	public void _0024SPd(ProChasmInfo _1)
	{
		if (_1 == null)
		{
			_0024YAb = null;
			return;
		}
		if (_0024YAb == null)
		{
			_0024YAb = new GlobalEventOfChasm();
		}
		_0024YAb.UpdateGlobalEventOfChasm(_1);
	}

	public void _0024tPd(ProChasmInfo _1)
	{
		if (_0024YAb == null)
		{
			_0024YAb = new GlobalEventOfChasm();
		}
		_0024YAb.UpdateGlobalEventOfChasm(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _0024YAb._0024cdd()));
	}

	public override IEnumerable<int> _0024TPd()
	{
		if (_0024YAb != null)
		{
			return _0024YAb._0024add();
		}
		return EnumerableEmptyRefs.EmptyChasmGlobalEffectList;
	}

	public override void _0024uPd(int _1, int _1, bool _1, DateTime _1)
	{
		if (_0024YAb != null && _0024YAb._0024cdd() == _1)
		{
			_0024YAb._0024xCd(_1)?._0024rCd(_1, _1);
		}
		base._0024uPd(_1, _1, _1, _1);
	}

	public override void _0024UPd(ProChasmInfo _1)
	{
		if (_0024YAb == null)
		{
			_0024YAb = new GlobalEventOfChasm();
		}
		_0024YAb.UpdateGlobalEventOfChasm(_1);
		base._0024UPd(_1);
	}

	public override bool _0024vPd()
	{
		if (_0024YAb != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			return _0024YAb._0024bdd(dateTime);
		}
		return false;
	}
}
