using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class FinishSecretsDailyCopyNetTask : BattleFinishedNetTask
{
	private new ProjectUPlayerContext m_playerContext;

	private SecretsDailyCopyFinishedInterfaceInfo m_info;

	private SecretsCopyType m_copyType;

	private int m_id;

	private int m_entrustId;

	private BattleRecord m_battleRecord;

	private ProFriendAidRewardInfo m_friendAidRewardInfo;

	public ProFriendAidRewardInfo friendAidRewardInfo => m_friendAidRewardInfo;

	public SecretsDailyCopyFinishedInterfaceInfo info => m_info;

	public SecretsCopyType copyType => m_copyType;

	public int id => m_id;

	public FinishSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, int p3, BattleRecord p4)
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_battleRecord = p4;
		m_copyType = p1;
		m_id = p2;
		m_entrustId = p3;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnSecretsDailyCopyFinishedAck += OnSecretsDailyCopyFinishedAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnSecretsDailyCopyFinishedAck -= OnSecretsDailyCopyFinishedAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (m_playerContext != null)
		{
			flag = m_playerContext.SendSecretsDailyCopyFinishedReq(m_copyType, m_id, m_entrustId, m_battleRecord);
		}
		return flag;
	}

	private void OnSecretsDailyCopyFinishedAck(int p1, SecretsDailyCopyFinishedInterfaceInfo p2, ProFriendAidRewardInfo p3)
	{
		m_result = p1;
		m_info = p2;
		m_friendAidRewardInfo = p3;
		OnTransactionComplete();
	}
}
