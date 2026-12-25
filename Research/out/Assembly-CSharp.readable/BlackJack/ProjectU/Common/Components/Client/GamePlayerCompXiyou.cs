using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompXiyou : GamePlayerCompXiyouBase, IGamePlayerCompXiyou, IGamePlayerCompXiyouBase, IGamePlayerComp, IGamePlayerXiyouBase, IXiyouGameEnv, IGamePlayerXiyou, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IXiyouDataContainer _0024hgb;

	private IGamePlayerCompBattle _0024Hgb;

	public GamePlayerCompXiyou(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hgb = _0024NrB()._0024KRd() as IXiyouDataContainer;
		_0024Hgb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024bfD(XiyouGameInfo p1)
	{
		_0024xrc(p1);
	}

	public void _0024BfD()
	{
		_0024Xrc();
	}

	public void _0024cfD(XiyouWayPointInfo p1)
	{
		_0024yrc(p1);
	}

	public void _0024CfD(int p1, List<int> p2)
	{
		_0024Yrc(p1, p2);
	}

	public void _0024dfD(int p1, List<int> p2, XiyouEventInfo p3)
	{
		_0024Zrc(p1, p2, p3);
	}

	public void _0024DfD(List<XiyouGetRewardReqParam> p1)
	{
		_0024zrc(p1);
	}

	public void _0024efD(XiyouOpenedCardPackInfo p1, int p2, int p3)
	{
		_0024aRc(p1);
		if (p3 != 0 && p2 != 0)
		{
			_0024dRc(p2, p3);
		}
	}

	public void _0024EfD(List<int> p1)
	{
		_0024ARc(p1);
	}

	public void _0024ffD(int p1, int p2)
	{
		m_compBattleBase._0024MKd(p2);
		_0024kRc(p1);
	}

	public void _0024FfD(BattleRecord p1, XiyouWayPointBattleResultInfo p2)
	{
		if (p2.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024Hgb._0024QUd();
			_0024MRc(p2, p1, battleResultStatInfo._0024Sfb());
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024gfD(int p1, XiyouGameRecordInfo p2)
	{
		if (p2 != null)
		{
			if (p1 > 0)
			{
				_0024hgb._0024MME(p2);
			}
			else
			{
				_0024hgb._0024ugD(p2);
			}
		}
	}

	public void _0024GfD(int p1)
	{
		_0024hgb._0024nME(p1);
	}

	public int _0024hfD()
	{
		return _0024lRc();
	}

	public int _0024HfD()
	{
		return _0024ORc();
	}

	public int _0024ifD()
	{
		return _0024pRc();
	}

	public XiyouGameRecordInfo _0024IfD()
	{
		return _0024PRc();
	}

	public DateTime _0024jfD(int p1)
	{
		XiyouBossInfo xiyouBossInfo = _0024hgb._0024oME();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024VNb())
		{
			return DateTime.MinValue;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024wNb(p1);
		if (xiyouBossBattleInfo == null)
		{
			return DateTime.MinValue;
		}
		int num = xiyouBossBattleInfo._0024vNb();
		return xiyouBossInfo.UnlockTime.AddDays(num);
	}

	public void _0024JfD(int p1, int p2, int p3)
	{
		m_compBattleBase._0024MKd(p3);
		_0024NRc(p1, p2);
	}

	public void _0024kfD(BattleRecord p1, XiyouBossBattleResultInfo p2)
	{
		if (p2.IsWin)
		{
			BattleResultStatInfo battleResultStatInfo = _0024Hgb._0024QUd();
			_0024qRc(p2, p1, battleResultStatInfo._0024Sfb());
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024KfD(int p1, int p2)
	{
		_0024dRc(p1, p2);
	}

	public bool _0024lfD(int p1, int p2, out int p3)
	{
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(p1);
		if (configDataXiyouChooseEventInfo == null)
		{
			p3 = 14312;
			return false;
		}
		if (p2 < 0 || p2 >= configDataXiyouChooseEventInfo.XiyouEffectList.Count)
		{
			p3 = 14305;
			return false;
		}
		ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(p2));
		if (configDataXiyouChooseEffectInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!_0024FRc(configDataXiyouChooseEffectInfo.ConditionList))
		{
			p3 = 14321;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024LfD(int p1, int p2)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1);
		if (configDataXiyouRelicsInfo == null || m_lbGame == null)
		{
			return;
		}
		_0024HRc().TryGetValue(p1, out var value);
		int stackLimit = configDataXiyouRelicsInfo.StackLimit;
		for (int i = 0; i < p2; i++)
		{
			if (stackLimit > 0 && value >= stackLimit)
			{
				break;
			}
			_0024IRc(_0024sKB(p1));
			value++;
		}
	}

	private XiyouRelicInfo _0024sKB(int p1)
	{
		return new XiyouRelicInfo(p1, 0uL);
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return true;
	}

	public bool _0024tTd(BattleType p1)
	{
		return false;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}
}
