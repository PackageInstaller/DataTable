using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TurnTableAllRewardUIController : UIControllerBase
{
	private struct STTurnRewardInfo(BagItem p1, bool p2, int p3)
	{
		public BagItem m_item = p1;

		public int m_weight = p3;

		public bool m_haveGot = p2;
	}

	private Comparison<STTurnRewardInfo> m_comparison;

	private GameObject m_itemParent;

	private List<STTurnRewardInfo> m_rewards = new List<STTurnRewardInfo>(10);

	public void ShowTurnPoolRewards(GameObject p1, ulong p2)
	{
		m_itemParent = p1;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent, 0);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xZD(p2);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		LBTurntableOperationalActivityBase lBTurntableOperationalActivityBase = iLBOperationalActivityBase as LBTurntableOperationalActivityBase;
		int p3 = lBTurntableOperationalActivityBase?._0024qke() ?? 0;
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(p3);
		if (lBTurntableOperationalActivityBase == null || configDataFateTurntablePool == null || null == m_itemParent)
		{
			return;
		}
		RepeatedField<int> poolConf = configDataFateTurntablePool.PoolConf;
		int num = 0;
		m_rewards.Clear();
		if (m_comparison == null)
		{
			m_comparison = CompareItem;
		}
		for (int num2 = poolConf.Count - 1; num2 >= 0; num2--)
		{
			ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(poolConf.get_Item(num2));
			bool p4 = lBTurntableOperationalActivityBase._0024Pke().Contains(configDataFateTurntableRewardInfo.ID);
			if (configDataFateTurntableRewardInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataFateTurntableRewardInfo.Reward, out var p5);
				num = ((!(configDataFateTurntableRewardInfo.Title == "SSR")) ? ((configDataFateTurntableRewardInfo.Title == "SR") ? 1 : ((configDataFateTurntableRewardInfo.Title == "R") ? 2 : 3)) : 0);
				if (p5 != null && p5.Count > 0)
				{
					m_rewards.Add(new STTurnRewardInfo(p5.get_Item(0), p4, num));
				}
			}
		}
		m_rewards.Sort(m_comparison);
		int childCount = m_itemParent.transform.childCount;
		for (int i = 0; i < childCount && i < m_rewards.Count; i++)
		{
			STTurnRewardInfo sTTurnRewardInfo = m_rewards.get_Item(i);
			Transform child = m_itemParent.transform.GetChild(i);
			child.gameObject.SetActiveSafely(p2: true);
			child.gameObject.GetOrAddComponent<OPATTurnTableRewardItemUIController>().ShowItemInfo(sTTurnRewardInfo.m_item, sTTurnRewardInfo.m_haveGot);
		}
	}

	private int CompareItem(STTurnRewardInfo p1, STTurnRewardInfo p2)
	{
		if (p1.m_weight != p2.m_weight)
		{
			return p1.m_weight - p2.m_weight;
		}
		if (p1.m_item != null && p2.m_item != null)
		{
			return p1.m_item.m_itemId - p2.m_item.m_itemId;
		}
		return 0;
	}
}
