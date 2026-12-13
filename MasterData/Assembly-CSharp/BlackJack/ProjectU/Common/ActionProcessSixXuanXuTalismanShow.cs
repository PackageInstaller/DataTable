using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSixXuanXuTalismanShow : ActionProcess
{
	public List<SixXuanXuTalismanRateInfo> m_talismanRateInfoList = new List<SixXuanXuTalismanRateInfo>();

	public int m_baseDamageRate;

	public int m_finalDamageRate;

	public ActionProcessSixXuanXuTalismanShow(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SixXuanXuTalismanShow;
	}
}
