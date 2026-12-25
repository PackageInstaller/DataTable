using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class PlayerBasicInfoDataSectionBase : DataSection
{
	public PlayerBasicInfo m_playerBasicInfo;

	public DateTime m_funcProgressPoint;

	public DateTime m_skinShowProgressPoint;

	public PlayerBasicRedPointInfo m_redPointInfo;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_BasicInfo;
	}

	public void _0024BWc(PlayerBasicInfo p1)
	{
		m_playerBasicInfo = p1;
	}
}
