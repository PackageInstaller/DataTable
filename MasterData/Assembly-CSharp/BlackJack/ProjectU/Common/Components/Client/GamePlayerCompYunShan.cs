using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompYunShan : GamePlayerCompYunShanBase, IGamePlayerCompYunShan, IGamePlayerCompYunShanBase, IGamePlayerComp, IGamePlayerYunShanBase, IGamePlayerYunShan
{
	private IYunShanDataContainer _0024igb;

	private IGamePlayerCompBag _0024Igb;

	private IGamePlayerCompBattle _0024jgb;

	public GamePlayerCompYunShan(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024igb = _0024NrB()._0024GRd() as IYunShanDataContainer;
		_0024Igb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024jgb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024mfD(int p1, int p2, bool p3, int p4)
	{
		_0024DSc(p1, p2, p3, p4);
	}

	public void _0024MfD(int p1, int p2, bool p3, int p4)
	{
		_0024eSc(p1, p2, p3, p4);
	}

	public void _0024nfD(int p1, List<BagItem> p2)
	{
		_0024Igb._0024Rud(p2);
		_0024ysc(p1);
	}

	public YunShanActorInfo _0024NfD(int p1, int p2)
	{
		return _0024igb._0024xME(p1, p2);
	}

	public IEnumerable<YunShanActorInfo> _0024ofD(int p1)
	{
		return _0024igb._0024XME(p1);
	}

	public void _0024OfD(int p1, int p2)
	{
		_0024aSc(p1);
		_0024jgb._0024MKd(p2);
	}

	public void _0024pfD(int p1, List<BagItem> p2, YunShanEventBattleResult p3)
	{
		_0024Igb._0024Rud(p2);
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		if (configDataYunShanEventInfo != null && configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			p3.StatisticsInfo = _0024jgb._0024QUd()._0024Sfb();
		}
		_0024ASc(p1, p3);
	}

	public IEnumerable<YunShanGuardInfo> _0024PfD(int p1)
	{
		return _0024igb._0024vgD(p1);
	}

	public YunShanGuardInfo _0024qfD(int p1, int p2)
	{
		return _0024igb._0024VgD(p1, p2);
	}

	public void _0024QfD(int p1, int p2, ushort p3, int p4)
	{
		_0024CSc(p1, p2, p3, p4);
	}

	public void _0024rfD(int p1, int p2, ushort p3)
	{
		_0024dSc(p1, p2, p3);
	}

	public void _0024RfD(int p1, int p2)
	{
		_0024FSc(p1);
		_0024jgb._0024MKd(p2);
	}

	public void _0024sfD(int p1, bool p2, List<BagItem> p3, BattleRecord p4)
	{
		_0024Igb._0024Rud(p3);
		BattleResultStatInfo battleResultStatInfo = _0024jgb._0024QUd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024qkD(), out var value);
		_0024gSc(p1, p2, value, p4, battleResultStatInfo._0024Sfb());
	}

	public void _0024SfD(int p1, List<BagItem> p2)
	{
		_0024Igb._0024Rud(p2);
		_0024GSc(p1);
	}

	public YunShanClientData _0024tfD(int p1)
	{
		return _0024igb._0024wgD(p1);
	}

	public void _0024TfD(int p1, YunShanRefineDemonSingleGameStatistic p2)
	{
		_0024iSc(p1, p2);
	}
}
