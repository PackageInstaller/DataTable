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

	protected SweepInstanceBase(ItemGetApproachData p1)
	{
		BattleResultCollectionPool battleResultCollectionPool = new BattleResultCollectionPool();
		m_battleResultPool = battleResultCollectionPool.BattleResultPool;
		m_itemGetApproachData = p1;
	}

	public void StartSweep(int p1, Action<bool, int, bool, BattleResultDataCollection> p2 = null)
	{
		if (p1 <= 0)
		{
			return;
		}
		m_sweepTotalCount = p1;
		if (!PreCheck(() =>
		{
			StartSweep(p1, p2);
		}))
		{
			return;
		}
		BattleResultDataCollection battleResultDataCollection = m_battleResultPool.Get();
		battleResultDataCollection.Init();
		m_runningDatas.Add(battleResultDataCollection);
		Debug.Log("Need Sweep Count:" + m_sweepTotalCount);
		SendSweepNetTask(p1, (bool flag, int arg) =>
		{
			if (flag)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				Singleton<EventManager>.Instance._0024bOb(EventID.RepetitiveSweepComplete);
				UpdateData();
				UpdateTotalBattleResult();
			}
			else
			{
				ClearRunningData();
			}
			if (p2 != null)
			{
				p2(flag, arg, p1 > 1, TotalResultCollection);
			}
		});
	}

	private bool PreCheck(Action p1)
	{
		if (!CanSweepSpecifiedTimes(m_sweepTotalCount, out var supplementItemCount, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2);
			return false;
		}
		if (supplementItemCount > 0)
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_SupplementTimesToContinuousSweep.GetString(), supplementItemCount, GetSweepSupplementItemName()), () =>
			{
				SupplementSweepTimes(supplementItemCount, (bool flag) =>
				{
					if (flag && p1 != null)
					{
						p1();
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
				BuyEnergyUITask.StartUITask(lackOfEnergy, p2: true);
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
			bool p;
			foreach (BagItem normalReward in battleResultDataCollection2.normalRewardList)
			{
				Merge(battleResultDataCollection.normalRewardList, normalReward, out p);
			}
			foreach (BagItem dailyReward in battleResultDataCollection2.dailyRewardList)
			{
				BagItem key = Merge(battleResultDataCollection.dailyRewardList, dailyReward, out p);
				if (p)
				{
					m_itemStatesDict.set_Item(key, RewardItemWithTagUIController.ERewardState.Daily);
				}
				m_itemStatesDict.set_Item(dailyReward, RewardItemWithTagUIController.ERewardState.Daily);
			}
			foreach (BagItem newbeeReward in battleResultDataCollection2.newbeeRewardList)
			{
				BagItem key2 = Merge(battleResultDataCollection.newbeeRewardList, newbeeReward, out p);
				if (p)
				{
					m_itemStatesDict.set_Item(key2, RewardItemWithTagUIController.ERewardState.Newbee);
				}
				m_itemStatesDict.set_Item(newbeeReward, RewardItemWithTagUIController.ERewardState.Newbee);
			}
			foreach (BagItem blessReward in battleResultDataCollection2.blessRewardList)
			{
				BagItem key3 = Merge(battleResultDataCollection.blessRewardList, blessReward, out p);
				if (p)
				{
					m_itemStatesDict.set_Item(key3, RewardItemWithTagUIController.ERewardState.Bless);
				}
				m_itemStatesDict.set_Item(blessReward, RewardItemWithTagUIController.ERewardState.Bless);
			}
		}
	}

	private BagItem Merge(List<BagItem> p1, BagItem p2, out bool p3)
	{
		BagItem bagItem = p1.Find((BagItem bagItem2) => bagItem2.m_itemId == p2.m_itemId && bagItem2.ItemConfig.ItemType == p2.ItemConfig.ItemType);
		p3 = bagItem == null;
		if (p2 is SoulItemInfo)
		{
			p1.Add(p2);
		}
		else if (p3)
		{
			p1.Add(p2._0024fid());
		}
		else
		{
			bagItem.m_count += p2.m_count;
		}
		p1.Sort(UIUtility.OnBagItemSort);
		if (!p3)
		{
			return bagItem;
		}
		return p2;
	}

	public int GetTotalExpDiff()
	{
		return GetNthExp(0);
	}

	public int GetNthExp(int p1)
	{
		if (p1 < 0 || p1 >= m_datas.Count)
		{
			return 0;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		BattleResultDataCollection battleResultDataCollection = m_datas.get_Item(p1);
		if (p1 == 0 || p1 == m_datas.Count - 1)
		{
			return LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, gamePlayer._0024wjD(), gamePlayer._0024xjD(), battleResultDataCollection.prePlayerLevel, battleResultDataCollection.prePlayerExp);
		}
		BattleResultDataCollection battleResultDataCollection2 = m_datas.get_Item(p1 + 1);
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

	protected virtual bool HasEnoughSweepTicket(int p1)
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

	protected virtual bool CanSweepSpecifiedTimes(int p1, out int p2, out string p3)
	{
		p2 = 0;
		bool flag = p1 <= GetSweepDailyLimitLeft();
		p3 = (flag ? string.Empty : StringTableId.StringTableId_ContinuousSweepInstanceCountNotEnough.GetString());
		return flag;
	}

	protected virtual void SupplementSweepTimes(int p1, Action<bool> p2)
	{
		p2?.Invoke(obj: false);
	}

	public virtual int GetTotalEnergyNeeded(int p1)
	{
		throw new NotImplementedException();
	}

	private bool HashEnoughEnergy(int p1, out int p2)
	{
		int totalEnergyNeeded = GetTotalEnergyNeeded(p1);
		int num = GameStaticVar.gamePlayer._0024AJD();
		bool flag = num >= totalEnergyNeeded;
		p2 = ((!flag) ? (totalEnergyNeeded - num) : 0);
		return flag;
	}

	protected virtual void OnSweepSuccess(bool p1, int p2 = 0)
	{
	}

	protected void SendSweepNetTask(int p1, Action<bool, int> p2)
	{
		if (p1 == 0)
		{
			Debug.Log("Batch Sweep Finshed all");
			p2(arg1: true, 0);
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
					p2(arg1: true, 0);
				}
			});
			return;
		}
		SendSingleSweepNetTask(battleResult, (int num) =>
		{
			if (num == 0)
			{
				m_runningDatas.Add(battleResult);
				SendSweepNetTask(p1 - 1, p2);
			}
			else
			{
				p2(m_sweepTotalCount != p1, num);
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

	protected virtual void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		throw new NotImplementedException();
	}

	protected virtual void SendMultiSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
	}
}
