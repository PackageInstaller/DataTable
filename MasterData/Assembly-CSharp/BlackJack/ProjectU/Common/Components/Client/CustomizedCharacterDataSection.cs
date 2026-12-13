using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CustomizedCharacterDataSection : CustomizedCharacterDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CustomizedCharacterDataSectionNtf customizedCharacterDataSectionNtf = _1 as CustomizedCharacterDataSectionNtf;
		_0024Kcb((ushort)customizedCharacterDataSectionNtf.Version, (ushort)customizedCharacterDataSectionNtf.Version);
		PVPInited = customizedCharacterDataSectionNtf.PVPCharInited;
		foreach (ProCustomizedCharacterInfo pVPChar in customizedCharacterDataSectionNtf.PVPCharList)
		{
			CustomizedCharacterInfo customizedCharacterInfo = PBTransformer._0024VYb(pVPChar);
			_0024RUc(customizedCharacterInfo);
		}
	}
}
