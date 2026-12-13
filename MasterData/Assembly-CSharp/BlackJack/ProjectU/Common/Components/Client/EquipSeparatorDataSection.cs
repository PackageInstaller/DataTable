using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EquipSeparatorDataSection : EquipSeparatorDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		EquipSeparatorDataSectionNtf equipSeparatorDataSectionNtf = _1 as EquipSeparatorDataSectionNtf;
		_0024jcb((ushort)equipSeparatorDataSectionNtf.Version, (ushort)equipSeparatorDataSectionNtf.Version);
		foreach (ProEquipSeparatorEntityInfo allEntityInfo in equipSeparatorDataSectionNtf.AllEntityInfos)
		{
			EquipSeparatorEntityInfo equipSeparatorEntityInfo = PBTransformer._0024gzb(allEntityInfo);
			_0024aQc(equipSeparatorEntityInfo);
		}
	}
}
