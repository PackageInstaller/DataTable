using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldWorldClassicDataContainer : OldWorldClassicDataContainerBase, IOldWorldClassicDataContainer, IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSection _0024eeb;

	public override void _0024UZd(OldWorldClassicDataSectionBase _1)
	{
		base._0024UZd(_1);
		_0024eeb = _1 as OldWorldClassicDataSection;
	}
}
