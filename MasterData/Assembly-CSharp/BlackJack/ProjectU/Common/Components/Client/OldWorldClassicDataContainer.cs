using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldWorldClassicDataContainer : OldWorldClassicDataContainerBase, IOldWorldClassicDataContainer, IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSection _0024cgb;

	public override void _0024sED(OldWorldClassicDataSectionBase _1)
	{
		base._0024sED(_1);
		_0024cgb = _1 as OldWorldClassicDataSection;
	}
}
