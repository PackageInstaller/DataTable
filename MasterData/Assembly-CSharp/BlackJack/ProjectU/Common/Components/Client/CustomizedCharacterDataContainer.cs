using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CustomizedCharacterDataContainer : CustomizedCharacterDataContainerBase, ICustomizedCharacterDataContainer, ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSection _0024TFb;

	public override void _0024eED(CustomizedCharacterDataSectionBase _1)
	{
		base._0024eED(_1);
		_0024TFb = _1 as CustomizedCharacterDataSection;
	}
}
