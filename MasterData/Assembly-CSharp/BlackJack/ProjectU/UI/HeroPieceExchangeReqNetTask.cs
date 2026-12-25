using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HeroPieceExchangeReqNetTask : NetWorkTaskBase
{
	public Action<int, long> EventOnExchangeAck;

	private List<int> mExchangeFrags = new List<int>();

	public HeroPieceExchangeReqNetTask(List<int> p1)
	{
		mExchangeFrags.Clear();
		mExchangeFrags.AddRange(p1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnRecycleCharacterFragments += OnExchangeFragmentAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRecycleCharacterFragments -= OnExchangeFragmentAck;
		}
	}

	private void OnExchangeFragmentAck(int p1, long p2)
	{
		Stop();
		if (EventOnExchangeAck != null)
		{
			EventOnExchangeAck(p1, p2);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRecycleCharacterFragmentsReq(mExchangeFrags);
	}
}
