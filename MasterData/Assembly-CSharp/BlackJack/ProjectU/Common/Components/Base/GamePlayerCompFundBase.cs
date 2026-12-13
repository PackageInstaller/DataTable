using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFundBase : GamePlayerCompBase, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGameEventPipeListener
{
	private IFundDataContainerBase _0024jKb;

	private IGamePlayerCompEventPipeBase _0024JKb;

	private IGamePlayerCompOperationalActivityBase _0024kKb;

	protected GamePlayerCompFundBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Fund";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (_0024kKb == null)
		{
			return;
		}
		_0024kKb.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
				{
					_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", iLBOperationalActivityBase._0024pIe(), value);
				}
				else
				{
					int num = _0024jKb._0024sze();
					if (num == value)
					{
						_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024pIe(), value, num);
					}
					else
					{
						_0024jKb._0024Tze(value);
						_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024pIe(), value, num);
					}
				}
			}
		};
		_0024kKb.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value == _0024jKb._0024sze())
			{
				_0024jKb._0024Tze(0);
				_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024gQB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", iLBOperationalActivityBase._0024pIe(), value);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jKb = _0024fQB()._0024Wqd();
		_0024JKb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024kKb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024kKb.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
				{
					_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", iLBOperationalActivityBase._0024pIe(), value);
				}
				else
				{
					int num = _0024jKb._0024sze();
					if (num == value)
					{
						_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024pIe(), value, num);
					}
					else
					{
						_0024jKb._0024Tze(value);
						_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", iLBOperationalActivityBase._0024pIe(), value, num);
					}
				}
			}
		};
		_0024kKb.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value == _0024jKb._0024sze())
			{
				_0024jKb._0024Tze(0);
				_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024gQB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", iLBOperationalActivityBase._0024pIe(), value);
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024JKb._0024PsD(this);
		return true;
	}

	public bool _0024cUD(int _1, out int _1)
	{
		ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(_1);
		if (configDataFundDailySignRewardInfo == null)
		{
			_1 = 10600;
			return false;
		}
		FundInfo fundInfo = _0024jKb._0024Sze();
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

	protected void _0024YTB(int _1)
	{
		_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.ReceiveAllFundRewards, _1));
	}

	public bool _0024CUD(int _1)
	{
		FundInfo fundInfo = _0024jKb._0024Sze();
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

	public FundInfo _0024dUD()
	{
		return _0024jKb._0024Sze();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
				_0024DUD(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024zTB();
			break;
		}
	}

	private void _0024zTB()
	{
		FundInfo fundInfo = _0024jKb._0024Sze();
		if (fundInfo.Id > 0 && fundInfo.IsActive)
		{
			int signDayCount = fundInfo.SignDayCount;
			_0024jKb._0024tze();
			_0024gQB("GamePlayerCompFundBase::OnPlayerLoginDay IncreaseSignDayCount before = {0} after = {1}", signDayCount, fundInfo.SignDayCount);
		}
	}

	protected virtual bool _0024DUD(int _1)
	{
		FundInfo fundInfo = _0024jKb._0024Sze();
		_0024gQB("GamePlayerCompFundBase::OnBuyBattlePassGift id = {0} giftStoreItemId = {1}", fundInfo.Id, _1);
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
		_0024jKb._0024uze();
		_0024jKb._0024tze();
		_0024gQB("GamePlayerCompBattlePassBase::Activated FundId={0}", fundInfo.Id);
		return true;
	}

	private void _0024ZTB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() != OperationalActivityType.OperationalActivityType_WeekFund)
		{
			return;
		}
		if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1._0024pIe(), out var value))
		{
			_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", _1._0024pIe(), value);
			return;
		}
		int num = _0024jKb._0024sze();
		if (num == value)
		{
			_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", _1._0024pIe(), value, num);
		}
		else
		{
			_0024jKb._0024Tze(value);
			_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
			_0024gQB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", _1._0024pIe(), value, num);
		}
	}

	private void _0024auB(ILBOperationalActivityBase _1)
	{
		if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1._0024pIe(), out var value) && value == _0024jKb._0024sze())
		{
			_0024jKb._0024Tze(0);
			_0024JKb._0024QsD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
			_0024gQB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", _1._0024pIe(), value);
		}
	}
}
