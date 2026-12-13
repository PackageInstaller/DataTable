using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFundBase : GamePlayerCompBase, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGameEventPipeListener
{
	private IFundDataContainerBase _0024jIb;

	private IGamePlayerCompEventPipeBase _0024JIb;

	private IGamePlayerCompOperationalActivityBase _0024kIb;

	protected GamePlayerCompFundBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Fund";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (_0024kIb == null)
		{
			return;
		}
		_0024kIb.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
				{
					_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", iLBOperationalActivityBase._0024dCe(), value);
				}
				else
				{
					int num = _0024jIb._0024ySe();
					if (num == value)
					{
						_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024dCe(), value, num);
					}
					else
					{
						_0024jIb._0024ZSe(value);
						_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024dCe(), value, num);
					}
				}
			}
		};
		_0024kIb.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value) && value == _0024jIb._0024ySe())
			{
				_0024jIb._0024ZSe(0);
				_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024lPB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", iLBOperationalActivityBase._0024dCe(), value);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jIb = _0024kPB()._0024TLd();
		_0024JIb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024kIb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024kIb.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
				{
					_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", iLBOperationalActivityBase._0024dCe(), value);
				}
				else
				{
					int num = _0024jIb._0024ySe();
					if (num == value)
					{
						_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024dCe(), value, num);
					}
					else
					{
						_0024jIb._0024ZSe(value);
						_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024dCe(), value, num);
					}
				}
			}
		};
		_0024kIb.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value) && value == _0024jIb._0024ySe())
			{
				_0024jIb._0024ZSe(0);
				_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024lPB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", iLBOperationalActivityBase._0024dCe(), value);
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024JIb._0024ZMD(this);
		return true;
	}

	public bool _0024mpD(int _1, out int _1)
	{
		ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(_1);
		if (configDataFundDailySignRewardInfo == null)
		{
			_1 = 10600;
			return false;
		}
		FundInfo fundInfo = _0024jIb._0024YSe();
		if (fundInfo.Id != configDataFundDailySignRewardInfo.FundID)
		{
			_1 = 10601;
			return false;
		}
		if (!fundInfo.IsActive)
		{
			_1 = 10602;
			return false;
		}
		if (fundInfo.AlreadyGotRewardIds.Contains(configDataFundDailySignRewardInfo.ID))
		{
			_1 = 10603;
			return false;
		}
		if (fundInfo.SignDayCount < configDataFundDailySignRewardInfo.DailySignCount)
		{
			_1 = 10604;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024DtB(int _1)
	{
		_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.ReceiveAllFundRewards, _1));
	}

	public bool _0024MpD(int _1)
	{
		FundInfo fundInfo = _0024jIb._0024YSe();
		if (fundInfo.Id != _1)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataFundDailySignRewardInfo> item in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataFundDailySignRewardInfo()
			where keyValuePair.Value.FundID == _1
			select keyValuePair)
		{
			int key = item.Key;
			if (!fundInfo.AlreadyGotRewardIds.Contains(key))
			{
				return false;
			}
		}
		return true;
	}

	public FundInfo _0024npD()
	{
		return _0024jIb._0024YSe();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.BuyItemFromGiftStore,
			GameEventIdDefine.PlayerLoginDay
		};
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.BuyItemFromGiftStore:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024NpD(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024etB();
			break;
		}
	}

	private void _0024etB()
	{
		FundInfo fundInfo = _0024jIb._0024YSe();
		if (fundInfo.Id > 0 && fundInfo.IsActive)
		{
			int signDayCount = fundInfo.SignDayCount;
			_0024jIb._0024zSe();
			_0024lPB("GamePlayerCompFundBase::OnPlayerLoginDay IncreaseSignDayCount before = {0} after = {1}", signDayCount, fundInfo.SignDayCount);
		}
	}

	protected virtual bool _0024NpD(int _1)
	{
		FundInfo fundInfo = _0024jIb._0024YSe();
		_0024lPB("GamePlayerCompFundBase::OnBuyBattlePassGift id = {0} giftStoreItemId = {1}", fundInfo.Id, _1);
		if (fundInfo.Id <= 0)
		{
			return false;
		}
		ConfigDataFundInfo configDataFundInfo = ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		if (configDataFundInfo == null)
		{
			return false;
		}
		if (configDataFundInfo.ActiveGiftStoreItemId != _1)
		{
			return false;
		}
		_0024jIb._0024ate();
		_0024jIb._0024zSe();
		_0024lPB("GamePlayerCompBattlePassBase::Activated FundId={0}", fundInfo.Id);
		return true;
	}

	private void _0024EtB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() != OperationalActivityType.OperationalActivityType_WeekFund)
		{
			return;
		}
		if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1._0024dCe(), out var value))
		{
			_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", _1._0024dCe(), value);
			return;
		}
		int num = _0024jIb._0024ySe();
		if (num == value)
		{
			_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", _1._0024dCe(), value, num);
		}
		else
		{
			_0024jIb._0024ZSe(value);
			_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
			_0024lPB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", _1._0024dCe(), value, num);
		}
	}

	private void _0024ftB(ILBOperationalActivityBase _1)
	{
		if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1._0024dCe(), out var value) && value == _0024jIb._0024ySe())
		{
			_0024jIb._0024ZSe(0);
			_0024JIb._0024AnD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
			_0024lPB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", _1._0024dCe(), value);
		}
	}
}
