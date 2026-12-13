using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuild : GamePlayerCompGuildBase, IGamePlayerCompGuild, IGamePlayerCompGuildBase, IGamePlayerComp, IGamePlayerGuildBase, IGamePlayerGuild
{
	private IGuild _0024KDb;

	public GamePlayerCompGuild(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += delegate
		{
			if (_0024KDb != null)
			{
				_0024KDb.ResetTalentTodayItemNextRefreshTime();
			}
		};
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		_0024mxd()?.Tick();
		base._0024DUd(_1);
	}

	public IGuild _0024mxd()
	{
		return _0024KDb;
	}

	public void _0024Mxd(IGuild _1)
	{
		_0024KDb = _1;
	}

	public override List<int> _0024nxd()
	{
		if (_0024KDb == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024KDb.GetInCoolingCharIds();
	}

	protected void _0024cIB()
	{
	}

	protected void _0024CIB(int _1)
	{
		if (_0024KDb != null)
		{
			_0024KDb.ResetTalentTodayItemNextRefreshTime();
		}
	}
}
