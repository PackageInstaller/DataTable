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
		_0024Kcb((ushort)playerBasicInfoDataSectionNtf.Version, (ushort)playerBasicInfoDataSectionNtf.Version);
		_0024GVc(PBTransformer._0024MdB(playerBasicInfoDataSectionNtf.PlayerBasicInfo));
		m_funcProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.FuncProgressPoint);
		m_skinShowProgressPoint = new DateTime(playerBasicInfoDataSectionNtf.SkinShowProgressPoint);
		m_redPointInfo = PBTransformer._0024mdB(playerBasicInfoDataSectionNtf.RedPointInfo);
	}
}
