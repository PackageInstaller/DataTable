using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MailDataSectionBase : DataSection
{
	public UpdateCacheList<Mail> m_mailCache = new UpdateCacheList<Mail>();

	public Dictionary<ulong, int> m_instanceId2CacheIndex = new Dictionary<ulong, int>();

	public int m_globalMailId;

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Mail;
	}
}
