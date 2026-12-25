using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgFixMaterialExchangeNtf : PersistentMsgBase
{
	public List<FixMaterialExchangeCharData> m_charDataList = new List<FixMaterialExchangeCharData>();

	public PersistentMsgFixMaterialExchangeNtf()
	{
		m_type = PersistentMsgType.FixMaterialExchange;
	}
}
