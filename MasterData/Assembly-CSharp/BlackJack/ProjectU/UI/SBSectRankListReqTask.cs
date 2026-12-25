using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SBSectRankListReqTask : NetWorkTaskBase
{
	public List<SBSectRankListUserSummaryInfo> Users { get; private set; }

	public int CurRank { get; private set; }

	public SBSectRankListReqTask()
		: base(10f, p2: true, p3: false)
	{
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectRankListAck += OnSBSectRankListAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectRankListAck -= OnSBSectRankListAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return flag & projectUPlayerContext.SendSBSectRankListReq();
	}

	private void OnSBSectRankListAck(int p1, int p2, List<SBSectRankListUserSummaryInfo> p3)
	{
		Result = p1;
		CurRank = p2;
		Users = p3;
		OnTransactionComplete();
	}
}
