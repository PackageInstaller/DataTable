using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGuild : GamePlayerCompGuildBase, IGamePlayerCompGuild, IGamePlayerCompGuildBase, IGamePlayerComp, IGamePlayerGuildBase, IGamePlayerGuild
{
	private IGuild _0024OBb;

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

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBasicCtxBase.EventOnPlayerLevelUp += delegate
		{
			if (_0024OBb != null)
			{
				_0024OBb.ResetTalentTodayItemNextRefreshTime();
			}
		};
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		_0024HSd()?.Tick();
		base._0024ZPd(_1);
	}

	public IGuild _0024HSd()
	{
		return _0024OBb;
	}

	public void _0024iSd(IGuild _1)
	{
		_0024OBb = _1;
	}

	public override List<int> _0024ISd()
	{
		if (_0024OBb == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024OBb.GetInCoolingCharIds();
	}

	protected void _0024QHB()
	{
	}

	protected void _0024rHB(int _1)
	{
		if (_0024OBb != null)
		{
			_0024OBb.ResetTalentTodayItemNextRefreshTime();
		}
	}
}
