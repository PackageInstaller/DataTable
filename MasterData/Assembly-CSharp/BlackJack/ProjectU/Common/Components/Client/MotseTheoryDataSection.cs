using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class MotseTheoryDataSection : MotseTheoryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		MotseTheoryDataSectionNtf motseTheoryDataSectionNtf = p1 as MotseTheoryDataSectionNtf;
		_0024PCb((ushort)motseTheoryDataSectionNtf.Version, (ushort)motseTheoryDataSectionNtf.Version);
		foreach (ProMotseTheoryUnit unitInfo in motseTheoryDataSectionNtf.UnitInfos)
		{
			MotseTheoryUnit motseTheoryUnit = PBTransformer._0024CCB(unitInfo);
			m_motseInfos.set_Item(motseTheoryUnit.Id, motseTheoryUnit);
		}
	}
}
