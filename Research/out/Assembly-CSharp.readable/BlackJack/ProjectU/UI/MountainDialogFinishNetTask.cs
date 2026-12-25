using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainDialogFinishNetTask : ProjectUNetWorkTansactionTask
{
	private int m_index;

	private List<BagItem> m_rewardList;

	public int index => m_index;

	public List<BagItem> rewardList => m_rewardList;

	public MountainDialogFinishNetTask(int p1)
	{
		m_index = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainDialogEventAck += OnMountainDialogEventAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainDialogEventAck -= OnMountainDialogEventAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainDialogEventReq(m_index);
		}
		return result;
	}

	private void OnMountainDialogEventAck(int p1, int p2, List<BagItem> p3)
	{
		m_result = p1;
		m_index = p2;
		m_rewardList = p3;
		OnTransactionComplete();
	}
}
