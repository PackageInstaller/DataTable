using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompXiyou : GamePlayerCompXiyouBase, IGamePlayerCompXiyou, IGamePlayerCompXiyouBase, IGamePlayerComp, IGamePlayerXiyouBase, IXiyouGameEnv, IGamePlayerXiyou, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IXiyouDataContainer _0024JFb;

	private IGamePlayerCompBattle _0024kFb;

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
		_0024JFb = _0024fQB()._0024IQd() as IXiyouDataContainer;
		_0024kFb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024zDD(XiyouGameInfo _1)
	{
		_0024dQc(_1);
	}

	public void _0024ZDD()
	{
		_0024DQc();
	}

	public void _0024aeD(XiyouWayPointInfo _1)
	{
		_0024eQc(_1);
	}

	public void _0024AeD(int _1, List<int> _1)
	{
		_0024EQc(_1, _1);
	}

	public void _0024beD(int _1, List<int> _1, XiyouEventInfo _1)
	{
		_0024FQc(_1, _1, _1);
	}

	public void _0024BeD(List<XiyouGetRewardReqParam> _1)
	{
		_0024fQc(_1);
	}

	public void _0024ceD(XiyouOpenedCardPackInfo _1, int _1, int _1)
	{
		_0024gQc(_1);
		if (_1 != 0 && _1 != 0)
		{
			_0024jQc(_1, _1);
		}
	}

	public void _0024CeD(List<int> _1)
	{
		_0024GQc(_1);
	}

	public void _0024deD(int _1, int _1)
	{
		m_compBattleBase._0024KJd(_1);
		_0024qQc(_1);
	}

	public void _0024DeD(BattleRecord _1, XiyouWayPointBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024kFb._0024OTd();
			_0024SQc(_1, _1, battleResultStatInfo._0024MEb());
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024eeD(int _1, XiyouGameRecordInfo _1)
	{
		if (_1 != null)
		{
			if (_1 > 0)
			{
				_0024JFb._0024vlE(_1);
			}
			else
			{
				_0024JFb._0024sfD(_1);
			}
		}
	}

	public void _0024EeD(int _1)
	{
		_0024JFb._0024VlE(_1);
	}

	public int _0024feD()
	{
		return _0024rQc();
	}

	public int _0024FeD()
	{
		return _0024UQc();
	}

	public int _0024geD()
	{
		return _0024vQc();
	}

	public XiyouGameRecordInfo _0024GeD()
	{
		return _0024VQc();
	}

	public DateTime _0024heD(int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024JFb._0024WlE();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024Pnb())
		{
			return DateTime.MinValue;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024qnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			return DateTime.MinValue;
		}
		int num = xiyouBossBattleInfo._0024pnb();
		return xiyouBossInfo.UnlockTime.AddDays(num);
	}

	public void _0024HeD(int _1, int _1, int _1)
	{
		m_compBattleBase._0024KJd(_1);
		_0024TQc(_1, _1);
	}

	public void _0024ieD(BattleRecord _1, XiyouBossBattleResultInfo _1)
	{
		if (_1.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024kFb._0024OTd();
			_0024wQc(_1, _1, battleResultStatInfo._0024MEb());
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024IeD(int _1, int _1)
	{
		_0024jQc(_1, _1);
	}

	public bool _0024jeD(int _1, int _1, out int _1)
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
		if (!_0024LQc(configDataXiyouChooseEffectInfo.ConditionList))
		{
			_1 = 14321;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024JeD(int _1, int _1)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1);
		if (configDataXiyouRelicsInfo == null || m_lbGame == null)
		{
			return;
		}
		_0024NQc().TryGetValue(_1, out var value);
		int stackLimit = configDataXiyouRelicsInfo.StackLimit;
		for (int i = 0; i < _1; i++)
		{
			if (stackLimit > 0 && value >= stackLimit)
			{
				break;
			}
			_0024OQc(_0024JkB(_1));
			value++;
		}
	}

	private XiyouRelicInfo _0024JkB(int _1)
	{
		return new XiyouRelicInfo(_1, 0uL);
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024rSd(BattleType _1)
	{
		return false;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		return true;
	}
}
