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

	public GuildBattleAttackFinishNetTask(ulong _1, int _1, int _1, BattleRecord _1)
	{
		m_teamId = _1;
		m_targetGuildId = _1;
		m_attackIndex = _1;
		m_record = _1;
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

	private void OnGetInfoAck(int _1, GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		m_attackSimpleInfo = _1;
		Result = _1;
		Stop();
	}
}
