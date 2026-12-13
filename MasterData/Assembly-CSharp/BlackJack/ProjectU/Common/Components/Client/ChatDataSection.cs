using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ChatDataSection : ChatDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ChatDataSectionNtf chatDataSectionNtf = _1 as ChatDataSectionNtf;
		ClearInitedData();
		m_bannedTime = new DateTime(chatDataSectionNtf.BannedTime);
		m_bannedReason = chatDataSectionNtf.BannedReason;
		m_bannedType = chatDataSectionNtf.BannedType;
		foreach (ProChatReportEntry chatReportEntry in chatDataSectionNtf.ChatReportEntries)
		{
			m_chatReportEntries.Add(PBTransformer._0024dyb(chatReportEntry));
		}
		m_recentChatPlayerList.AddRange(chatDataSectionNtf.RecentChatPlayerList);
		_0024jcb((ushort)chatDataSectionNtf.Version, (ushort)chatDataSectionNtf.Version);
	}
}
