using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuRroGetBattleFormationNetTask : NetWorkTaskBase
{
	private int m_entryId;

	private string m_userId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<CharSimpleInfo> Formations { get; private set; }

	public JiuRuRroGetBattleFormationNetTask(int _1, string _1)
	{
		m_entryId = _1;
		m_userId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuRuProBattleRecordInfoReq(m_entryId, m_userId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleRecordInfoAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleRecordInfoAck -= OnNetAck;
	}

	private void OnNetAck(int _1, string _1, JiuRuProBattleCompletedInfo _1)
	{
		if (_1 != null)
		{
			Formations = _1.CharInfos;
		}
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
