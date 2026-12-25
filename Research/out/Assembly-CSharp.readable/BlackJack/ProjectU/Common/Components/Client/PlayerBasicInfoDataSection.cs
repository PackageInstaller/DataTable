using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PlayerBasicInfoDataSection : PlayerBasicInfoDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		PlayerBasicInfoDataSectionNtf playerBasicInfoDataSectionNtf = p1 as PlayerBasicInfoDataSectionNtf;
		_0024PCb((ushort)playerBasicInfoDataSectionNtf.Version, (ushort)playerBasicInfoDataSectionNtf.Version);
		_0024BWc(PBTransformer._0024uDB(playerBasicInfoDataSectionNtf.PlayerBasicInfo));
		m_funcProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.FuncProgressPoint);
		m_skinShowProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.SkinShowProgressPoint);
		m_redPointInfo = PBTransformer._0024TDB(playerBasicInfoDataSectionNtf.RedPointInfo);
	}
}
