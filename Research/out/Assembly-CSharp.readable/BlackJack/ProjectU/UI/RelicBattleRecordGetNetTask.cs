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

	public RelicBattleRecordGetNetTask(List<string> p1, int p2, int p3, int p4, bool p5 = true)
		: base(10f, p2: false, p5)
	{
		m_userIdList = p1;
		m_entryId = p2;
		m_completeType = p4;
		m_rType = p3;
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

	private void OnAck(int p1, int p2, int p3, List<RelicBattleCompletedInfo> p4, List<RelicBattleCompletedInfo> p5, List<RelicBattleCompletedInfo> p6)
	{
		Result = p1;
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		TotalDamageCompInfos = p4;
		CharDamageCompInfos = p5;
		SkillDamageCompInfos = p6;
		OnTransactionComplete();
	}
}
