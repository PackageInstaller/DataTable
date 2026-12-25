using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackFinishNetTask : NetWorkTaskBase
{
	private GuildBattleAttackFormationFinishInterfaceInfo m_attackSimpleInfo;

	private ulong m_targetGuildId;

	private int m_attackIndex;

	private int m_teamId;

	private BattleRecord m_record;

	public List<BagItem> CompleteRewardList
	{
		get
		{
			if (m_attackSimpleInfo != null)
			{
				return m_attackSimpleInfo.CompletedRewards;
			}
			return null;
		}
	}

	public GuildBattleAttackFinishNetTask(ulong p1, int p2, int p3, BattleRecord p4)
	{
		m_teamId = p3;
		m_targetGuildId = p1;
		m_attackIndex = p2;
		m_record = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAttackFormationFinishAck += OnGetInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAttackFormationFinishAck -= OnGetInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleAttackFormationFinishReq(m_targetGuildId, m_attackIndex, m_teamId, m_record);
		}
		return true;
	}

	private void OnGetInfoAck(int p1, GuildBattleAttackFormationFinishInterfaceInfo p2)
	{
		m_attackSimpleInfo = p2;
		Result = p1;
		Stop();
	}
}
