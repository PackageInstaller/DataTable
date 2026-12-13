using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DanmakuDataSectionBase : DataSection
{
	protected DateTime m_bannedTime = DateTime.MinValue;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Danmaku;
	}

	public bool _0024TUc(DateTime _1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime >= _1;
		}
		return false;
	}

	public bool _0024uUc(DateTime _1)
	{
		if (m_bannedTime != DateTime.MinValue)
		{
			return m_bannedTime < _1;
		}
		return false;
	}
}
