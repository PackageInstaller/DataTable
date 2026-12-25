using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CustomizedCharacterDataSection : CustomizedCharacterDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		CustomizedCharacterDataSectionNtf customizedCharacterDataSectionNtf = p1 as CustomizedCharacterDataSectionNtf;
		_0024PCb((ushort)customizedCharacterDataSectionNtf.Version, (ushort)customizedCharacterDataSectionNtf.Version);
		PVPInited = customizedCharacterDataSectionNtf.PVPCharInited;
		foreach (ProCustomizedCharacterInfo pVPChar in customizedCharacterDataSectionNtf.PVPCharList)
		{
			CustomizedCharacterInfo p2 = PBTransformer._0024dZb(pVPChar);
			_0024MVc(p2);
		}
	}
}
