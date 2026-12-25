using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RecycleCharacterFootprintNetTask : NetWorkTaskBase
{
	public List<BagItem> m_items;

	private int m_chrID;

	public RecycleCharacterFootprintNetTask(int p1)
	{
		m_chrID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnRecycleCharacterFootprintAck += OnBigStarSelectAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRecycleCharacterFootprintAck -= OnBigStarSelectAck;
		}
	}

	private void OnBigStarSelectAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_items = p3;
		Stop();
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRecycleCharacterFootprintReq(m_chrID);
	}
}
