using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuCollectNetTask : NetWorkTaskBase
{
	private List<CliqueChallengeCliqueType> m_cliqueTypeList = new List<CliqueChallengeCliqueType>();

	private int m_materialIndex;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public bool IsBigSuccess
	{
		get
		{
			bool result = false;
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueAccumulateCollectRewardDropId), list);
			foreach (ItemInfo item in list)
			{
				int num = 0;
				foreach (BagItem reward in RewardList)
				{
					if (reward.m_itemId == item.ItemId)
					{
						num += reward.m_count;
					}
				}
				if (num >= item.Count)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public List<BagItem> RewardList { get; set; }

	public JianghuCollectNetTask(List<int> p1, int p2)
	{
		m_cliqueTypeList.Clear();
		foreach (int item in p1)
		{
			m_cliqueTypeList.Add((CliqueChallengeCliqueType)item);
		}
		m_materialIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeCollectReq(m_cliqueTypeList.get_Item(0), m_materialIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeCollectAck += OnSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeCollectAck -= OnSweepAck;
	}

	private void OnSweepAck(int p1, List<CliqueChallengeCliqueType> p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		RewardList = new List<BagItem>(p4);
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
