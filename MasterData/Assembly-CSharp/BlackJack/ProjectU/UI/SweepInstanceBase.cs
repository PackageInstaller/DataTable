using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU2.Pool;

namespace BlackJack.ProjectU.UI;

public abstract class SweepInstanceBase
{
	private Dictionary<BagItem, RewardItemWithTagUIController.ERewardState> m_itemStatesDict = new Dictionary<BagItem, RewardItemWithTagUIController.ERewardState>();

	protected BlackJack.ProjectU2.Pool.ObjectPool<BattleResultDataCollection> m_battleResultPool;

	private int m_sweepTotalCount;

	private readonly ItemGetApproachData m_itemGetApproachData;

	private List<BattleResultDataCollection> m_datas = new List<BattleResultDataCollection>();

	private List<BattleResultDataCollection> m_runningDatas = new List<BattleResultDataCollection>();

	protected virtual bool IsSupportMultiSweep => false;

	public BattleResultDataCollection TotalResultCollection => m_datas.FirstOrDefault();

	public int BatchSweepMaxCount => Math.Min(10, Math.Max(0, GetSweepDailyLimitLeft()));

	protected int SweepTotalCount => m_sweepTotalCount;

	protected SweepInstanceBase(ItemGetApproachData _1)
	{
		BattleResultCollectionPool battleResultCollectionPool = new BattleResultCollectionPool();
		m_battleResultPool = battleResultCollectionPool.BattleResultPool;
		m_itemGetApproachData = _1;
	}

	public void StartSweep(int _1, Action<bool, int, bool, BattleResultDataCollection> _1 = null)
	{
		if (_1 <= 0)
		{
			return;
		}
		m_sweepTotalCount = _1;
		if (!PreCheck(() =>
		{
			StartSweep(_1, _1);
		}))
		{
			return;
		}
		BattleResultDataCollection battleResultDataCollection = m_battleResultPool.Get();
		battleResultDataCollection.Init();
		m_runningDatas.Add(battleResultDataCollection);
		Debug.Log("Need Sweep Count:" + m_sweepTotalCount);
		SendSweepNetTask(_1, (bool flag, int arg) =>
		{
			if (flag)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				Singleton<EventManager>.Instance._0024RNb(EventID.RepetitiveSweepComplete);
				UpdateData();
				UpdateTotalBattleResult();
			}
			else
			{
				ClearRunningData();
			}
			if (_1 != null)
			{
				_1(flag, arg, _1 > 1, TotalResultCollection);
			}
		});
	}

	private bool PreCheck(Action _1)
	{
		if (!CanSweepSpecifiedTimes(m_sweepTotalCount, out var supplementItemCount, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2);
			return false;
		}
		if (supplementItemCount > 0)
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_SupplementTimesToContinuousSweep.GetString(), supplementItemCount, GetSweepSupplementItemName()), () =>
			{
				SupplementSweepTimes(supplementItemCount, (bool flag) =>
				{
					if (flag && _1 != null)
					{
						_1();
					}
				});
			}, null);
			return false;
		}
		if (!HasEnoughSweepTicket(m_sweepTotalCount))
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_ContinuousSweepNoSweepItem.GetString(), GetSweepTicketName()), null);
			return false;
		}
		if (!HashEnoughEnergy(m_sweepTotalCount, out var lackOfEnergy))
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_ContinuousSweepNoEnergy.GetString(), lackOfEnergy), () =>
			{
				BuyEnergyUITask.StartUITask(lackOfEnergy, _1: true);
			}, null);
			return false;
		}
		return true;
	}

	private void ClearRunningData()
	{
		foreach (BattleResultDataCollection runningData in m_runningDatas)
		{
			m_battleResultPool.Release(runningData);
		}
		m_runningDatas.Clear();
	}

	private void UpdateTotalBattleResult()
	{
		BattleResultDataCollection battleResultDataCollection = m_datas.get_Item(0);
		m_itemStatesDict.Clear();
		for (int i = 1; i < m_datas.Count; i++)
		{
			BattleResultDataCollection battleResultDataCollection2 = m_datas.get_Item(i);
			bool ;
			foreach (BagItem normalReward in battleResultDataCollection2.normalRewardList)
			{
				Merge(battleResultDataCollection.normalRewardList, normalReward, out );
			}
			foreach (BagItem dailyReward in battleResultDataCollection2.dailyRewardList)
			{
				BagItem key = Merge(battleResultDataCollection.dailyRewardList, dailyReward, out );
				if ()
				{
					m_itemStatesDict.set_Item(key, RewardItemWithTagUIController.ERewardState.Daily);
				}
				m_itemStatesDict.set_Item(dailyReward, RewardItemWithTagUIController.ERewardState.Daily);
			}
			foreach (BagItem newbeeReward in battleResultDataCollection2.newbeeRewardList)
			{
				BagItem key2 = Merge(battleResultDataCollection.newbeeRewardList, newbeeReward, out );
				if ()
				{
					m_itemStatesDict.set_Item(key2, RewardItemWithTagUIController.ERewardState.Newbee);
				}
				m_itemStatesDict.set_Item(newbeeReward, RewardItemWithTagUIController.ERewardState.Newbee);
			}
			foreach (BagItem blessReward in battleResultDataCollection2.blessRewardList)
			{
				BagItem key3 = Merge(battleResultDataCollection.blessRewardList, blessReward, out );
				if ()
				{
					m_itemStatesDict.set_Item(key3, RewardItemWithTagUIController.ERewardState.Bless);
				}
				m_itemStatesDict.set_Item(blessReward, RewardItemWithTagUIController.ERewardState.Bless);
			}
		}
	}

	private BagItem Merge(List<BagItem> _1, BagItem _1, out bool _1)
	{
		BagItem bagItem = _1.Find((BagItem bagItem2) => bagItem2.m_itemId == _1.m_itemId && bagItem2.ItemConfig.ItemType == _1.ItemConfig.ItemType);
		_1 = bagItem == null;
		if (_1 is SoulItemInfo)
		{
			_1.Add(_1);
		}
		else if (_1)
		{
			_1.Add(_1._0024bCd());
		}
		else
		{
			bagItem.m_count += _1.m_count;
		}
		_1.Sort(UIUtility.OnBagItemSort);
		if (!_1)
		{
			return bagItem;
		}
		return _1;
	}

	public int GetTotalExpDiff()
	{
		return GetNthExp(0);
	}

	public int GetNthExp(int _1)
	{
		if (_1 < 0 || _1 >= m_datas.Count)
		{
			return 0;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		BattleResultDataCollection battleResultDataCollection = m_datas.get_Item(_1);
		if (_1 == 0 || _1 == m_datas.Count - 1)
		{
			return LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, gamePlayer._0024VdD(), gamePlayer._0024WdD(), battleResultDataCollection.prePlayerLevel, battleResultDataCollection.prePlayerExp);
		}
		BattleResultDataCollection battleResultDataCollection2 = m_datas.get_Item(_1 + 1);
		return LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, battleResultDataCollection2.prePlayerLevel, battleResultDataCollection2.prePlayerExp, battleResultDataCollection.prePlayerLevel, battleResultDataCollection.prePlayerExp);
	}

	private void UpdateData()
	{
		foreach (BattleResultDataCollection data in m_datas)
		{
			m_battleResultPool.Release(data);
		}
		m_datas.Clear();
		foreach (BattleResultDataCollection runningData in m_runningDatas)
		{
			m_datas.Add(runningData);
		}
		m_runningDatas.Clear();
	}

	public virtual bool ShowBatchSweep()
	{
		return true;
	}

	protected virtual int GetSweepDailyLimitLeft()
	{
		return 32767;
	}

	protected virtual bool HasEnoughSweepTicket(int _1)
	{
		return true;
	}

	protected virtual string GetSweepTicketName()
	{
		return string.Empty;
	}

	protected virtual string GetSweepSupplementItemName()
	{
		return string.Empty;
	}

	protected virtual bool CanSweepSpecifiedTimes(int _1, out int _1, out string _1)
	{
		_1 = 0;
		bool flag = _1 <= GetSweepDailyLimitLeft();
		_1 = (flag ? string.Empty : StringTableId.StringTableId_ContinuousSweepInstanceCountNotEnough.GetString());
		return flag;
	}

	protected virtual void SupplementSweepTimes(int _1, Action<bool> _1)
	{
		_1?.Invoke(obj: false);
	}

	public virtual int GetTotalEnergyNeeded(int _1)
	{
		throw new NotImplementedException();
	}

	private bool HashEnoughEnergy(int _1, out int _1)
	{
		int totalEnergyNeeded = GetTotalEnergyNeeded(_1);
		int num = GameStaticVar.gamePlayer._0024aDD();
		bool flag = num >= totalEnergyNeeded;
		_1 = ((!flag) ? (totalEnergyNeeded - num) : 0);
		return flag;
	}

	protected virtual void OnSweepSuccess(bool _1, int _1 = 0)
	{
	}

	protected void SendSweepNetTask(int _1, Action<bool, int> _1)
	{
		if (_1 == 0)
		{
			Debug.Log("Batch Sweep Finshed all");
			_1(arg1: true, 0);
			return;
		}
		BattleResultDataCollection battleResult = m_battleResultPool.Get();
		battleResult.Init();
		if (IsSupportMultiSweep)
		{
			SendMultiSweepNetTask(battleResult, (int num) =>
			{
				if (num == 0)
				{
					m_runningDatas.Add(battleResult);
					_1(arg1: true, 0);
				}
			});
			return;
		}
		SendSingleSweepNetTask(battleResult, (int num) =>
		{
			if (num == 0)
			{
				m_runningDatas.Add(battleResult);
				SendSweepNetTask(_1 - 1, _1);
			}
			else
			{
				_1(m_sweepTotalCount != _1, num);
			}
		});
	}

	public IEnumerable<BattleResultDataCollection> ResultDataCollections()
	{
		for (int i = 1; i < m_datas.Count; i++)
		{
			yield return m_datas.get_Item(i);
		}
	}

	protected virtual void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void SendMultiSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
	}
}
