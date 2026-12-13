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
			UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_CliqueAccumulateSweepRewardDropId), list);
			foreach (ItemInfo itemInfo in list)
			{
				if (RewardList.Find((BagItem bagItem) => bagItem.m_itemId == itemInfo.ItemId) != null)
				{
					flag = true;
				}
			}
			return m_isBigSuccess | flag;
		}
	}

	public List<BagItem> RewardList { get; set; }

	public JianghuSweepNetTask(int _1, int _1)
	{
		m_cliqueType = _1;
		m_materialIndex = _1;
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

	private void OnSweepAck(int _1, bool _1, IEnumerable<BagItem> _1)
	{
		Result = _1;
		m_isBigSuccess = _1;
		RewardList = new List<BagItem>(_1);
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
