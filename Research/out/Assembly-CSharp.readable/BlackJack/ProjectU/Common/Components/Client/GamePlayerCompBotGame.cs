using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBotGame : GamePlayerCompBotGameBase, IGamePlayerCompBotGame, IGamePlayerCompBotGameBase, IGamePlayerComp, IGamePlayerBotGameBase, IGamePlayerBotGame
{
	private IBotGameDataContainer _0024Ndb;

	private IGamePlayerCompBag _0024odb;

	public GamePlayerCompBotGame(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ndb = _0024NrB()._0024tRd() as IBotGameDataContainer;
		_0024odb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024avd(BotGameDisplayInfo p1, BotGameSeasonRedisInfo p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024Ndb._0024wve(botGameGSEntryInfo.EntryId, p1);
			_0024Ndb._0024BVe(p2);
		}
	}

	public void _0024zQe(List<CharSimplestInfo> p1, List<int> p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		botGameGSEntryInfo.DisplayInfo.HiddenCharIds.Clear();
		botGameGSEntryInfo.DisplayInfo.HiddenCharIds.AddRange(p2);
		_0024Ndb._0024xve(botGameGSEntryInfo.EntryId, p1);
	}

	public void _0024bvd(int p1, bool p2, BotGameBottedInfo p3)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
		if (configDataItemInfo != null)
		{
			_0024odb._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, p2 ? (-1 * p1) : p1, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024Ndb._0024AVe(p3);
	}

	public void _0024Bvd(int p1, List<BagItem> p2)
	{
		if (p2 != null)
		{
			_0024odb._0024Rud(p2, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null)
		{
			_0024Ndb._0024yve(botGameGSEntryInfo.EntryId, p1);
		}
	}

	public void _0024cvd()
	{
		_0024tNB();
	}

	public void _0024Cvd(int p1, ulong p2, BattleRecord p3, BattleResultStatInfo p4)
	{
		_0024TNB(p1, p2, p3, p4);
	}

	public void _0024dvd(int p1, List<BagItem> p2)
	{
		if (p2 != null)
		{
			_0024odb._0024Rud(p2, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024uNB(p1);
	}

	public int _0024Dvd()
	{
		int val = _0024YNB()?.HisBattleScore ?? 0;
		int val2 = _0024Ndb._0024bVe()?.BeBottedScoreMax ?? 0;
		return Math.Max(val, val2);
	}

	public void _0024evd(int p1, List<BagItem> p2)
	{
		if (p2 != null)
		{
			_0024odb._0024Rud(p2, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024YNB();
		if (botGameGSEntryInfo != null)
		{
			_0024Ndb._0024Yve(botGameGSEntryInfo.EntryId, p1);
		}
	}

	public void _0024Evd()
	{
		_0024UNB();
	}

	public void _0024fvd(int p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		_0024vNB(p1, p2, p3);
	}
}
