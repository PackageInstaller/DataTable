using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class PlayerBasicInfoDataSectionBase : DataSection
{
	public PlayerBasicInfo m_playerBasicInfo;

	public DateTime m_funcProgressPoint;

	public DateTime m_skinShowProgressPoint;

	public PlayerBasicRedPointInfo m_redPointInfo;

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_BasicInfo;
	}

	public void _0024Lrc(PlayerBasicInfo _1)
	{
		m_playerBasicInfo = _1;
	}
}
