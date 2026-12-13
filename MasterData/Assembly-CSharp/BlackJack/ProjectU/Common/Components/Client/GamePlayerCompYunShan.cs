using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompYunShan : GamePlayerCompYunShanBase, IGamePlayerCompYunShan, IGamePlayerCompYunShanBase, IGamePlayerComp, IGamePlayerYunShanBase, IGamePlayerYunShan
{
	private IYunShanDataContainer _0024MDb;

	private IGamePlayerCompBag _0024nDb;

	private IGamePlayerCompBattle _0024NDb;

	public GamePlayerCompYunShan(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024MDb = _0024kPB()._0024Bmd() as IYunShanDataContainer;
		_0024nDb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024NDb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024Mzd(int _1, int _1, bool _1, int _1)
	{
		_0024RNc(_1, _1, _1, _1);
	}

	public void _0024nzd(int _1, int _1, bool _1, int _1)
	{
		_0024sNc(_1, _1, _1, _1);
	}

	public void _0024Nzd(int _1, List<BagItem> _1)
	{
		_0024nDb._0024LOd(_1);
		_0024mNc(_1);
	}

	public YunShanActorInfo _0024ozd(int _1, int _1)
	{
		return _0024MDb._0024peE(_1, _1);
	}

	public IEnumerable<YunShanActorInfo> _0024Ozd(int _1)
	{
		return _0024MDb._0024PeE(_1);
	}

	public void _0024pzd(int _1, int _1)
	{
		_0024oNc(_1);
		_0024NDb._0024Ifd(_1);
	}

	public void _0024Pzd(int _1, List<BagItem> _1, YunShanEventBattleResult _1)
	{
		_0024nDb._0024LOd(_1);
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo != null && configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			_1.StatisticsInfo = _0024NDb._0024Kpd()._0024lEb();
		}
		_0024ONc(_1, _1);
	}

	public IEnumerable<YunShanGuardInfo> _0024qzd(int _1)
	{
		return _0024MDb._0024UaD(_1);
	}

	public YunShanGuardInfo _0024Qzd(int _1, int _1)
	{
		return _0024MDb._0024vaD(_1, _1);
	}

	public void _0024rzd(int _1, int _1, ushort _1, int _1)
	{
		_0024QNc(_1, _1, _1, _1);
	}

	public void _0024Rzd(int _1, int _1, ushort _1)
	{
		_0024rNc(_1, _1, _1);
	}

	public void _0024szd(int _1, int _1)
	{
		_0024TNc(_1);
		_0024NDb._0024Ifd(_1);
	}

	public void _0024Szd(int _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024nDb._0024LOd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024NDb._0024Kpd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024PeD(), out var value);
		_0024uNc(_1, _1, value, _1, battleResultStatInfo._0024lEb());
	}

	public void _0024tzd(int _1, List<BagItem> _1)
	{
		_0024nDb._0024LOd(_1);
		_0024UNc(_1);
	}

	public YunShanClientData _0024Tzd(int _1)
	{
		return _0024MDb._0024VaD(_1);
	}

	public void _0024uzd(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		_0024wNc(_1, _1);
	}
}
