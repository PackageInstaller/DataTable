using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StarShiftDataSection : StarShiftDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		StarShiftDataSectionNtf starShiftDataSectionNtf = p1 as StarShiftDataSectionNtf;
		_0024PCb((ushort)starShiftDataSectionNtf.Version, (ushort)starShiftDataSectionNtf.Version);
		m_initialized = starShiftDataSectionNtf.Initialized;
		m_canGetReturnMaterials = starShiftDataSectionNtf.CanGetReturnMaterials;
		foreach (ProActorSignCultivateInfo cultivateInfo in starShiftDataSectionNtf.CultivateInfos)
		{
			ActorSignCultivateInfo p2 = PBTransformer._0024NFB(cultivateInfo);
			_0024TWc(p2);
		}
	}
}
