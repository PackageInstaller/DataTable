using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompXiyou : GamePlayerCompXiyouBase, IGamePlayerCompXiyou, IGamePlayerCompXiyouBase, IGamePlayerComp, IGamePlayerXiyouBase, IXiyouGameEnv, IGamePlayerXiyou, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IXiyouDataContainer _0024LDb;

	private IGamePlayerCompBattle _0024mDb;

	public GamePlayerCompXiyou(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024LDb = _0024kPB()._0024Fmd() as IXiyouDataContainer;
		_0024mDb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024Bzd(XiyouGameInfo _1)
	{
		_0024lMc(_1);
	}

	public void _0024czd()
	{
		_0024LMc();
	}

	public void _0024Czd(XiyouWayPointInfo _1)
	{
		_0024mMc(_1);
	}

	public void _0024dzd(int _1, List<int> _1)
	{
		_0024MMc(_1, _1);
	}

	public void _0024Dzd(int _1, List<int> _1, XiyouEventInfo _1)
	{
		_0024NMc(_1, _1, _1);
	}

	public void _0024ezd(List<XiyouGetRewardReqParam> _1)
	{
		_0024nMc(_1);
	}

	public void _0024Ezd(XiyouOpenedCardPackInfo _1, int _1, int _1)
	{
		_0024oMc(_1);
		if (_1 != 0 && _1 != 0)
		{
			_0024rMc(_1, _1);
		}
	}

	public void _0024fzd(List<int> _1)
	{
		_0024OMc(_1);
	}

	public void _0024Fzd(int _1, int _1)
	{
		m_compBattleBase._0024Ifd(_1);
		_0024yMc(_1);
	}

	public void _0024gzd(BattleRecord _1, XiyouWayPointBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024mDb._0024Kpd();
			_0024Anc(_1, _1, battleResultStatInfo._0024lEb());
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024Gzd(int _1, XiyouGameRecordInfo _1)
	{
		if (_1 != null)
		{
			if (_1 > 0)
			{
				_0024LDb._0024EeE(_1);
			}
			else
			{
				_0024LDb._0024TaD(_1);
			}
		}
	}

	public void _0024hzd(int _1)
	{
		_0024LDb._0024feE(_1);
	}

	public int _0024Hzd()
	{
		return _0024zMc();
	}

	public int _0024izd()
	{
		return _0024Cnc();
	}

	public int _0024Izd()
	{
		return _0024dnc();
	}

	public XiyouGameRecordInfo _0024jzd()
	{
		return _0024Dnc();
	}

	public DateTime _0024Jzd(int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024LDb._0024geE();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024mnb())
		{
			return DateTime.MinValue;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024Mnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			return DateTime.MinValue;
		}
		int num = xiyouBossBattleInfo._0024Lnb();
		return xiyouBossInfo.UnlockTime.AddDays(num);
	}

	public void _0024kzd(int _1, int _1, int _1)
	{
		m_compBattleBase._0024Ifd(_1);
		_0024Bnc(_1, _1);
	}

	public void _0024Kzd(BattleRecord _1, XiyouBossBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024mDb._0024Kpd();
			_0024enc(_1, _1, battleResultStatInfo._0024lEb());
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024lzd(int _1, int _1)
	{
		_0024rMc(_1, _1);
	}

	public bool _0024Lzd(int _1, int _1, out int _1)
	{
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(_1);
		if (configDataXiyouChooseEventInfo == null)
		{
			_1 = 14312;
			return false;
		}
		if (_1 < 0 || _1 >= configDataXiyouChooseEventInfo.XiyouEffectList.Count)
		{
			_1 = 14305;
			return false;
		}
		ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(_1));
		if (configDataXiyouChooseEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024TMc(configDataXiyouChooseEffectInfo.ConditionList))
		{
			_1 = 14321;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024mzd(int _1, int _1)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1);
		if (configDataXiyouRelicsInfo == null || m_lbGame == null)
		{
			return;
		}
		_0024VMc().TryGetValue(_1, out var value);
		int stackLimit = configDataXiyouRelicsInfo.StackLimit;
		for (int i = 0; i < _1; i++)
		{
			if (stackLimit > 0 && value >= stackLimit)
			{
				break;
			}
			_0024WMc(_0024KjB(_1));
			value++;
		}
	}

	private XiyouRelicInfo _0024KjB(int _1)
	{
		return new XiyouRelicInfo(_1, 0uL);
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024nod(BattleType _1)
	{
		return false;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}
}
