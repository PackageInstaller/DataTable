using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ULRBoxDataSection : ULRBoxDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ULRBoxDataSectionNtf uLRBoxDataSectionNtf = _1 as ULRBoxDataSectionNtf;
		_0024Kcb((ushort)uLRBoxDataSectionNtf.Version, (ushort)uLRBoxDataSectionNtf.Version);
		foreach (ProULRBoxInfo boxInfo in uLRBoxDataSectionNtf.BoxInfos)
		{
			ULRBoxInfo uLRBoxInfo = PBTransformer._0024GGB(boxInfo);
			m_allBox.set_Item(uLRBoxInfo.BoxId, uLRBoxInfo);
		}
	}
}
