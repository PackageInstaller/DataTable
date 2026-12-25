using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuild : GamePlayerCompGuildBase, IGamePlayerCompGuild, IGamePlayerCompGuildBase, IGamePlayerComp, IGamePlayerGuildBase, IGamePlayerGuild
{
	private IGuild _0024ieb;

	public GamePlayerCompGuild(IGamePlayerCompOwner p1)
		: base(p1)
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

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int p1) =>
		{
			if (_0024ieb != null)
			{
				_0024ieb.ResetTalentTodayItemNextRefreshTime();
			}
		};
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		_0024oyd()?.Tick();
		base._0024FVd(p1);
	}

	public IGuild _0024oyd()
	{
		return _0024ieb;
	}

	public void _0024Oyd(IGuild p1)
	{
		_0024ieb = p1;
	}

	public override List<int> _0024pyd()
	{
		if (_0024ieb == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024ieb.GetInCoolingCharIds();
	}

	protected void _0024KjB()
	{
	}

	protected void _0024ljB(int p1)
	{
		if (_0024ieb != null)
		{
			_0024ieb.ResetTalentTodayItemNextRefreshTime();
		}
	}
}
