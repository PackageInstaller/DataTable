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
	private struct STTurnRewardInfo(BagItem _1, bool _1, int _1)
	{
		public BagItem m_item = _1;

		public int m_weight = _1;

		public bool m_haveGot = _1;
	}

	private Comparison<STTurnRewardInfo> m_comparison;

	private GameObject m_itemParent;

	private List<STTurnRewardInfo> m_rewards = new List<STTurnRewardInfo>(10);

	public void ShowTurnPoolRewards(GameObject _1, ulong _1)
	{
		m_itemParent = _1;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent, 0);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024DTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		LBTurntableOperationalActivityBase lBTurntableOperationalActivityBase = iLBOperationalActivityBase as LBTurntableOperationalActivityBase;
		int num = lBTurntableOperationalActivityBase?._0024pCe() ?? 0;
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(num);
		if (lBTurntableOperationalActivityBase == null || configDataFateTurntablePool == null || null == m_itemParent)
		{
			return;
		}
		RepeatedField<int> poolConf = configDataFateTurntablePool.PoolConf;
		int num2 = 0;
		m_rewards.Clear();
		if (m_comparison == null)
		{
			m_comparison = CompareItem;
		}
		for (int num3 = poolConf.Count - 1; num3 >= 0; num3--)
		{
			ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(poolConf.get_Item(num3));
			bool flag = lBTurntableOperationalActivityBase._0024OCe().Contains(configDataFateTurntableRewardInfo.ID);
			if (configDataFateTurntableRewardInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataFateTurntableRewardInfo.Reward, out var _2);
				num2 = ((!(configDataFateTurntableRewardInfo.Title == "SSR")) ? ((configDataFateTurntableRewardInfo.Title == "SR") ? 1 : ((configDataFateTurntableRewardInfo.Title == "R") ? 2 : 3)) : 0);
				if (_2 != null && _2.Count > 0)
				{
					m_rewards.Add(new STTurnRewardInfo(_2.get_Item(0), flag, num2));
				}
			}
		}
		m_rewards.Sort(m_comparison);
		int childCount = m_itemParent.transform.childCount;
		for (int i = 0; i < childCount && i < m_rewards.Count; i++)
		{
			STTurnRewardInfo sTTurnRewardInfo = m_rewards.get_Item(i);
			Transform child = m_itemParent.transform.GetChild(i);
			child.gameObject.SetActiveSafely(_1: true);
			child.gameObject.GetOrAddComponent<OPATTurnTableRewardItemUIController>().ShowItemInfo(sTTurnRewardInfo.m_item, sTTurnRewardInfo.m_haveGot);
		}
	}

	private int CompareItem(STTurnRewardInfo _1, STTurnRewardInfo _1)
	{
		if (_1.m_weight != _1.m_weight)
		{
			return _1.m_weight - _1.m_weight;
		}
		if (_1.m_item != null && _1.m_item != null)
		{
			return _1.m_item.m_itemId - _1.m_item.m_itemId;
		}
		return 0;
	}
}
