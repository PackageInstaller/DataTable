using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ULRBoxDataSection : ULRBoxDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ULRBoxDataSectionNtf uLRBoxDataSectionNtf = p1 as ULRBoxDataSectionNtf;
		_0024PCb((ushort)uLRBoxDataSectionNtf.Version, (ushort)uLRBoxDataSectionNtf.Version);
		foreach (ProULRBoxInfo boxInfo in uLRBoxDataSectionNtf.BoxInfos)
		{
			ULRBoxInfo uLRBoxInfo = PBTransformer._0024ohB(boxInfo);
			m_allBox.set_Item(uLRBoxInfo.BoxId, uLRBoxInfo);
		}
	}
}
