using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuSweepNetTask : NetWorkTaskBase
{
	private int m_cliqueType;

	private int m_materialIndex;

	private bool m_isBigSuccess;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public bool IsBigSuccess
	{
		get
		{
			bool flag = false;
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueAccumulateSweepRewardDropId), list);
			foreach (ItemInfo itemInfo in list)
			{
				if (RewardList.Find((BagItem p1) => p1.m_itemId == itemInfo.ItemId) != null)
				{
					flag = true;
				}
			}
			return m_isBigSuccess | flag;
		}
	}

	public List<BagItem> RewardList { get; set; }

	public JianghuSweepNetTask(int p1, int p2)
	{
		m_cliqueType = p1;
		m_materialIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeSweepReq(m_cliqueType, m_materialIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSweepCliqueChallengeLevelAck += OnSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSweepCliqueChallengeLevelAck -= OnSweepAck;
	}

	private void OnSweepAck(int p1, bool p2, IEnumerable<BagItem> p3)
	{
		Result = p1;
		m_isBigSuccess = p2;
		RewardList = new List<BagItem>(p3);
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
