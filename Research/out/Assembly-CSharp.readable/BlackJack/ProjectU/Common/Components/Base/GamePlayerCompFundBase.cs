using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFundBase : GamePlayerCompBase, IGamePlayerCompFundBase, IGamePlayerComp, IGamePlayerFundBase, IGameEventPipeListener
{
	private IFundDataContainerBase _0024Glb;

	private IGamePlayerCompEventPipeBase _0024hlb;

	private IGamePlayerCompOperationalActivityBase _0024Hlb;

	protected GamePlayerCompFundBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Fund";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (_0024Hlb == null)
		{
			return;
		}
		_0024Hlb.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value))
				{
					_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", p1._0024eke(), value);
				}
				else
				{
					int num = _0024Glb._0024hAE();
					if (num == value)
					{
						_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
					}
					else
					{
						_0024Glb._0024IAE(value);
						_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
					}
				}
			}
		};
		_0024Hlb.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value) && value == _0024Glb._0024hAE())
			{
				_0024Glb._0024IAE(0);
				_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024OrB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", p1._0024eke(), value);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Glb = _0024NrB()._0024Yrd();
		_0024hlb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Hlb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Hlb.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WeekFund)
			{
				if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value))
				{
					_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", p1._0024eke(), value);
				}
				else
				{
					int num = _0024Glb._0024hAE();
					if (num == value)
					{
						_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
					}
					else
					{
						_0024Glb._0024IAE(value);
						_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
						_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
					}
				}
			}
		};
		_0024Hlb.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value) && value == _0024Glb._0024hAE())
			{
				_0024Glb._0024IAE(0);
				_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
				_0024OrB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", p1._0024eke(), value);
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024hlb._0024RtD(this);
		return true;
	}

	public bool _0024eVD(int p1, out int p2)
	{
		ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo = ConfigDataLoader.Instance.GetConfigDataFundDailySignRewardInfo(p1);
		if (configDataFundDailySignRewardInfo == null)
		{
			p2 = 10600;
			return false;
		}
		FundInfo fundInfo = _0024Glb._0024HAE();
		if (fundInfo.Id != configDataFundDailySignRewardInfo.FundID)
		{
			p2 = 10601;
			return false;
		}
		if (!fundInfo.IsActive)
		{
			p2 = 10602;
			return false;
		}
		if (fundInfo.AlreadyGotRewardIds.Contains(configDataFundDailySignRewardInfo.ID))
		{
			p2 = 10603;
			return false;
		}
		if (fundInfo.SignDayCount < configDataFundDailySignRewardInfo.DailySignCount)
		{
			p2 = 10604;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024hUB(int p1)
	{
		_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.ReceiveAllFundRewards, p1));
	}

	public bool _0024EVD(int p1)
	{
		FundInfo fundInfo = _0024Glb._0024HAE();
		if (fundInfo.Id != p1)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataFundDailySignRewardInfo> item in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataFundDailySignRewardInfo()
			where keyValuePair.Value.FundID == p1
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

	public FundInfo _0024fVD()
	{
		return _0024Glb._0024HAE();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.BuyItemFromGiftStore,
			GameEventIdDefine.PlayerLoginDay
		};
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.BuyItemFromGiftStore:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024FVD(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLoginDay:
			_0024HUB();
			break;
		}
	}

	private void _0024HUB()
	{
		FundInfo fundInfo = _0024Glb._0024HAE();
		if (fundInfo.Id > 0 && fundInfo.IsActive)
		{
			int signDayCount = fundInfo.SignDayCount;
			_0024Glb._0024iAE();
			_0024OrB("GamePlayerCompFundBase::OnPlayerLoginDay IncreaseSignDayCount before = {0} after = {1}", signDayCount, fundInfo.SignDayCount);
		}
	}

	protected virtual bool _0024FVD(int p1)
	{
		FundInfo fundInfo = _0024Glb._0024HAE();
		_0024OrB("GamePlayerCompFundBase::OnBuyBattlePassGift id = {0} giftStoreItemId = {1}", fundInfo.Id, p1);
		if (fundInfo.Id <= 0)
		{
			return false;
		}
		ConfigDataFundInfo configDataFundInfo = ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		if (configDataFundInfo == null)
		{
			return false;
		}
		if (configDataFundInfo.ActiveGiftStoreItemId != p1)
		{
			return false;
		}
		_0024Glb._0024jAE();
		_0024Glb._0024iAE();
		_0024OrB("GamePlayerCompBattlePassBase::Activated FundId={0}", fundInfo.Id);
		return true;
	}

	private void _0024iUB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_WeekFund)
		{
			return;
		}
		if (!ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value))
		{
			_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1}", p1._0024eke(), value);
			return;
		}
		int num = _0024Glb._0024hAE();
		if (num == value)
		{
			_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
		}
		else
		{
			_0024Glb._0024IAE(value);
			_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged, value));
			_0024OrB("GamePlayerCompFundBase::OnAddNewOperationActivity activityId = {0} activityFundId = {1} originFundId = {2}", p1._0024eke(), value, num);
		}
	}

	private void _0024IUB(ILBOperationalActivityBase p1)
	{
		if (ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1._0024eke(), out var value) && value == _0024Glb._0024hAE())
		{
			_0024Glb._0024IAE(0);
			_0024hlb._0024StD(new GameEventDefault(GameEventIdDefine.FundIdChanged));
			_0024OrB("GamePlayerCompFundBase::OnRuntimeRemoveOperationActivity activityId = {0} fundId = {1}", p1._0024eke(), value);
		}
	}
}
