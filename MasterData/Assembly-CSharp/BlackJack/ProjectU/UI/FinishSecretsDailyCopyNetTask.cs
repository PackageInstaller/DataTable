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

	public FinishSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, int _1, BattleRecord _1)
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_battleRecord = _1;
		m_copyType = _1;
		m_id = _1;
		m_entrustId = _1;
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

	private void OnSecretsDailyCopyFinishedAck(int _1, SecretsDailyCopyFinishedInterfaceInfo _1, ProFriendAidRewardInfo _1)
	{
		m_result = _1;
		m_info = _1;
		m_friendAidRewardInfo = _1;
		OnTransactionComplete();
	}
}
