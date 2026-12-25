using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Battle;

public class ArenaBattleFinishedNetTask : BattleFinishedNetTask
{
	private BattleRecord m_record;

	public List<BagItem> Rewards { get; private set; }

	public bool IsWin { get; set; }

	public int ArenaPointValueChanged { get; private set; }

	public ArenaBattleFinishedNetTask(BattleRecord p1)
	{
		m_record = p1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendArenaBattleFinishedReq(m_record);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnArenaBattleFinishedAck += OnRiftSectionBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnArenaBattleFinishedAck -= OnRiftSectionBattleFinishAck;
		}
	}

	private void OnRiftSectionBattleFinishAck(int p1, List<BagItem> p2, int p3, bool p4)
	{
		m_result = p1;
		Rewards = p2;
		IsWin = p4;
		ArenaPointValueChanged = p3;
		Stop();
	}
}
