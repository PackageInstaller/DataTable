using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PlayerBasicInfoDataSection : PlayerBasicInfoDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		PlayerBasicInfoDataSectionNtf playerBasicInfoDataSectionNtf = _1 as PlayerBasicInfoDataSectionNtf;
		_0024jcb((ushort)playerBasicInfoDataSectionNtf.Version, (ushort)playerBasicInfoDataSectionNtf.Version);
		_0024Lrc(PBTransformer._0024zCB(playerBasicInfoDataSectionNtf.PlayerBasicInfo));
		m_funcProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.FuncProgressPoint);
		m_skinShowProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.SkinShowProgressPoint);
		m_redPointInfo = PBTransformer._0024YCB(playerBasicInfoDataSectionNtf.RedPointInfo);
	}
}
