using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChatDataSectionBase : DataSection
{
	public DateTime m_bannedTime = DateTime.MinValue;

	public int m_bannedType;

	public string m_bannedReason;

	public List<ChatReportEntry> m_chatReportEntries = new List<ChatReportEntry>();

	public List<string> m_recentChatPlayerList = new List<string>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Chat;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recentChatPlayerList.Clear();
		m_chatReportEntries.Clear();
	}
}
