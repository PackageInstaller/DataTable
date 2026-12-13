using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBotGame : GamePlayerCompBotGameBase, IGamePlayerCompBotGame, IGamePlayerCompBotGameBase, IGamePlayerComp, IGamePlayerBotGameBase, IGamePlayerBotGame
{
	private IBotGameDataContainer _0024UAb;

	private IGamePlayerCompBag _0024vAb;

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
		_0024UAb = _0024kPB()._0024omd() as IBotGameDataContainer;
		_0024vAb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024upd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.Conf != null)
		{
			_0024UAb._0024nNe(botGameGSEntryInfo.EntryId, _1);
			_0024UAb._0024SNe(_1);
		}
	}

	public void _0024Upd(List<CharSimplestInfo> _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		_0024UAb._0024oNe(botGameGSEntryInfo.EntryId, _1);
	}

	public void _0024vpd(int _1, bool _1, BotGameBottedInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(botGameGSEntryInfo.Conf.BotPointId);
		if (configDataItemInfo != null)
		{
			_0024vAb._0024NcD(configDataItemInfo.ItemType, configDataItemInfo.ID, _1 ? (-1 * _1) : _1, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024UAb._0024RNe(_1);
	}

	public void _0024Vpd(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024vAb._0024LOd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null)
		{
			_0024UAb._0024pNe(botGameGSEntryInfo.EntryId, _1);
		}
	}

	public void _0024wpd()
	{
		_0024LmB();
	}

	public void _0024Wpd(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024mmB(_1, _1, _1, _1);
	}

	public void _0024xpd(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024vAb._0024LOd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		_0024MmB(_1);
	}

	public int _0024Xpd()
	{
		int val = _0024rmB()?.HisBattleScore ?? 0;
		int val2 = _0024UAb._0024sNe()?.BeBottedScoreMax ?? 0;
		return Math.Max(val, val2);
	}

	public void _0024ypd(int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			_0024vAb._0024LOd(_1, GameFunctionType.GameFunctionType_BotGame);
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024rmB();
		if (botGameGSEntryInfo != null)
		{
			_0024UAb._0024PNe(botGameGSEntryInfo.EntryId, _1);
		}
	}

	public void _0024Ypd()
	{
		_0024nmB();
	}

	public void _0024zpd(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024NmB(_1, _1, _1);
	}
}
