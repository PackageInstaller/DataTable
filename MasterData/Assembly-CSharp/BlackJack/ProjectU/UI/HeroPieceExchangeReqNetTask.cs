using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HeroPieceExchangeReqNetTask : NetWorkTaskBase
{
	public Action<int, long> EventOnExchangeAck;

	private List<int> mExchangeFrags = new List<int>();

	public HeroPieceExchangeReqNetTask(List<int> _1)
	{
		mExchangeFrags.Clear();
		mExchangeFrags.AddRange(_1);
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

	private void OnExchangeFragmentAck(int _1, long _1)
	{
		Stop();
		if (EventOnExchangeAck != null)
		{
			EventOnExchangeAck(_1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRecycleCharacterFragmentsReq(mExchangeFrags);
	}
}
