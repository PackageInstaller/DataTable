using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DanmakuDataSectionBase : DataSection
{
	protected DateTime m_bannedTime = DateTime.MinValue;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Danmaku;
	}

	public bool _0024OVc(DateTime p1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime >= p1;
		}
		return false;
	}

	public bool _0024pVc(DateTime p1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime < p1;
		}
		return false;
	}
}
