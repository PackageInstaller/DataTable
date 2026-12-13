using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CustomizedCharacterDataContainer : CustomizedCharacterDataContainerBase, ICustomizedCharacterDataContainer, ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSection _0024VDb;

	public override void _0024GZd(CustomizedCharacterDataSectionBase _1)
	{
		base._0024GZd(_1);
		_0024VDb = _1 as CustomizedCharacterDataSection;
	}
}
