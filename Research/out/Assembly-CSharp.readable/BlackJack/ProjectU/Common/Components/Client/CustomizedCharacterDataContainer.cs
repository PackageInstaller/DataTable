using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CustomizedCharacterDataContainer : CustomizedCharacterDataContainerBase, ICustomizedCharacterDataContainer, ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSection _0024rgb;

	public override void _0024gFD(CustomizedCharacterDataSectionBase p1)
	{
		base._0024gFD(p1);
		_0024rgb = p1 as CustomizedCharacterDataSection;
	}
}
