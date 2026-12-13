using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRecordGetNetTask : NetWorkTaskBase
{
	private List<string> m_userIdList;

	private int m_entryId;

	private int m_completeType;

	private int m_rType;

	public List<RelicBattleCompletedInfo> TotalDamageCompInfos { get; private set; }

	public List<RelicBattleCompletedInfo> CharDamageCompInfos { get; private set; }

	public List<RelicBattleCompletedInfo> SkillDamageCompInfos { get; private set; }

	public RelicBattleRecordGetNetTask(List<string> _1, int _1, int _1, int _1, bool _1 = true)
		: base(10f, _1: false, _1)
	{
		m_userIdList = _1;
		m_entryId = _1;
		m_completeType = _1;
		m_rType = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendRelicBattleRecordGetReq(m_userIdList, m_entryId, m_rType, m_completeType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRelicBattleRecordGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRelicBattleRecordGetAck -= OnAck;
	}

	private void OnAck(int _1, int _1, int _1, List<RelicBattleCompletedInfo> _1, List<RelicBattleCompletedInfo> _1, List<RelicBattleCompletedInfo> _1)
	{
		Result = _1;
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		TotalDamageCompInfos = _1;
		CharDamageCompInfos = _1;
		SkillDamageCompInfos = _1;
		OnTransactionComplete();
	}
}
