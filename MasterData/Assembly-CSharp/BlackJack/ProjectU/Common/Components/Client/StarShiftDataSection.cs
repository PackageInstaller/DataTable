using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StarShiftDataSection : StarShiftDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		StarShiftDataSectionNtf starShiftDataSectionNtf = _1 as StarShiftDataSectionNtf;
		_0024Kcb((ushort)starShiftDataSectionNtf.Version, (ushort)starShiftDataSectionNtf.Version);
		m_initialized = starShiftDataSectionNtf.Initialized;
		m_canGetReturnMaterials = starShiftDataSectionNtf.CanGetReturnMaterials;
		foreach (ProActorSignCultivateInfo cultivateInfo in starShiftDataSectionNtf.CultivateInfos)
		{
			ActorSignCultivateInfo actorSignCultivateInfo = PBTransformer._0024gfB(cultivateInfo);
			_0024YVc(actorSignCultivateInfo);
		}
	}
}
