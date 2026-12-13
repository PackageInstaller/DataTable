using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBotGame : GamePlayerCompBotGameBase, IGamePlayerCompBotGame, IGamePlayerCompBotGameBase, IGamePlayerComp, IGamePlayerBotGameBase, IGamePlayerBotGame
{
	private IBotGameDataContainer _0024qCb;

	private IGamePlayerCompBag _0024QCb;

	public GamePlayerCompBotGame(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024qCb = _0024fQB()._0024rQd() as IBotGameDataContainer;
		_0024QCb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024yTd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024qnB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024qCb._0024hue(botGameGSEntryInfo.EntryId, _1);
			_0024qCb._0024Mue(_1);
		}
	}

	public void _0024YTd(List<CharSimplestInfo> _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024qnB();
		_0024qCb._0024iue(botGameGSEntryInfo.EntryId, _1);
	}

	public void _0024zTd(int _1, bool _1, BotGameBottedInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024qnB();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
		if (configDataItemInfo != null)
		{
			_0024QCb._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1 ? (-1 * _1) : _1, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024qCb._0024Lue(_1);
	}

	public void _0024ZTd(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024QCb._0024Ptd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024qnB();
		if (botGameGSEntryInfo != null)
		{
			_0024qCb._0024jue(botGameGSEntryInfo.EntryId, _1);
		}
	}

	public void _0024aud()
	{
		_0024KnB();
	}

	public void _0024Aud(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024lnB(_1, _1, _1, _1);
	}

	public void _0024bud(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024QCb._0024Ptd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024LnB(_1);
	}

	public int _0024Bud()
	{
		int val = _0024qnB()?.HisBattleScore ?? 0;
		int val2 = _0024qCb._0024mue()?.BeBottedScoreMax ?? 0;
		return Math.Max(val, val2);
	}

	public void _0024cud(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024QCb._0024Ptd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024qnB();
		if (botGameGSEntryInfo != null)
		{
			_0024qCb._0024Jue(botGameGSEntryInfo.EntryId, _1);
		}
	}

	public void _0024Cud()
	{
		_0024mnB();
	}

	public void _0024dud(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024MnB(_1, _1, _1);
	}
}
