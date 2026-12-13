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

	public ArenaBattleFinishedNetTask(BattleRecord _1)
	{
		m_record = _1;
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

	private void OnRiftSectionBattleFinishAck(int _1, List<BagItem> _1, int _1, bool _1)
	{
		m_result = _1;
		Rewards = _1;
		IsWin = _1;
		ArenaPointValueChanged = _1;
		Stop();
	}
}
