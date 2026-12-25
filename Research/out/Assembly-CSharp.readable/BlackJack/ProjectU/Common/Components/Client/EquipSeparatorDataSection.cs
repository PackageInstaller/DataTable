using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EquipSeparatorDataSection : EquipSeparatorDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		EquipSeparatorDataSectionNtf equipSeparatorDataSectionNtf = p1 as EquipSeparatorDataSectionNtf;
		_0024PCb((ushort)equipSeparatorDataSectionNtf.Version, (ushort)equipSeparatorDataSectionNtf.Version);
		foreach (ProEquipSeparatorEntityInfo allEntityInfo in equipSeparatorDataSectionNtf.AllEntityInfos)
		{
			EquipSeparatorEntityInfo p2 = PBTransformer._0024tZb(allEntityInfo);
			_0024qVc(p2);
		}
	}
}
