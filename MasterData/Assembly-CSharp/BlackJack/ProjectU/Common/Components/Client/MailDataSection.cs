using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class MailDataSection : MailDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		MailDataSectionNtf mailDataSectionNtf = _1 as MailDataSectionNtf;
		PBTransformer._0024IBB(mailDataSectionNtf.Mails);
		_0024Kcb((ushort)mailDataSectionNtf.Version, (ushort)mailDataSectionNtf.Version);
		foreach (ProMail mail2 in mailDataSectionNtf.Mails)
		{
			Mail mail = PBTransformer._0024iBB(mail2);
			int value = m_mailCache._0024Anb(mail);
			m_instanceId2CacheIndex.Add(mail.InstanceId, value);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_instanceId2CacheIndex.Clear();
		m_mailCache._0024Enb();
	}
}
