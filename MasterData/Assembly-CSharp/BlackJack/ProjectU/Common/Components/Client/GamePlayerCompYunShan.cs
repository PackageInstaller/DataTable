using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompYunShan : GamePlayerCompYunShanBase, IGamePlayerCompYunShan, IGamePlayerCompYunShanBase, IGamePlayerComp, IGamePlayerYunShanBase, IGamePlayerYunShan
{
	private IYunShanDataContainer _0024KFb;

	private IGamePlayerCompBag _0024lFb;

	private IGamePlayerCompBattle _0024LFb;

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
		_0024KFb = _0024fQB()._0024EQd() as IYunShanDataContainer;
		_0024lFb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024LFb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024keD(int _1, int _1, bool _1, int _1)
	{
		_0024JRc(_1, _1, _1, _1);
	}

	public void _0024KeD(int _1, int _1, bool _1, int _1)
	{
		_0024kRc(_1, _1, _1, _1);
	}

	public void _0024leD(int _1, List<BagItem> _1)
	{
		_0024lFb._0024Ptd(_1);
		_0024eRc(_1);
	}

	public YunShanActorInfo _0024LeD(int _1, int _1)
	{
		return _0024KFb._0024FLE(_1, _1);
	}

	public IEnumerable<YunShanActorInfo> _0024meD(int _1)
	{
		return _0024KFb._0024gLE(_1);
	}

	public void _0024MeD(int _1, int _1)
	{
		_0024gRc(_1);
		_0024LFb._0024KJd(_1);
	}

	public void _0024neD(int _1, List<BagItem> _1, YunShanEventBattleResult _1)
	{
		_0024lFb._0024Ptd(_1);
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo != null && configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			_1.StatisticsInfo = _0024LFb._0024OTd()._0024MEb();
		}
		_0024GRc(_1, _1);
	}

	public IEnumerable<YunShanGuardInfo> _0024NeD(int _1)
	{
		return _0024KFb._0024tfD(_1);
	}

	public YunShanGuardInfo _0024oeD(int _1, int _1)
	{
		return _0024KFb._0024TfD(_1, _1);
	}

	public void _0024OeD(int _1, int _1, ushort _1, int _1)
	{
		_0024IRc(_1, _1, _1, _1);
	}

	public void _0024peD(int _1, int _1, ushort _1)
	{
		_0024jRc(_1, _1, _1);
	}

	public void _0024PeD(int _1, int _1)
	{
		_0024LRc(_1);
		_0024LFb._0024KJd(_1);
	}

	public void _0024qeD(int _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024lFb._0024Ptd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024LFb._0024OTd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024ojD(), out var value);
		_0024mRc(_1, _1, value, _1, battleResultStatInfo._0024MEb());
	}

	public void _0024QeD(int _1, List<BagItem> _1)
	{
		_0024lFb._0024Ptd(_1);
		_0024MRc(_1);
	}

	public YunShanClientData _0024reD(int _1)
	{
		return _0024KFb._0024ufD(_1);
	}

	public void _0024ReD(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		_0024oRc(_1, _1);
	}
}
