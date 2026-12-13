using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PlayerBasicInfoDataContainer : PlayerBasicInfoDataContainerBase, IPlayerBasicInfoDataContainer, IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSection _0024Cgb;

	public override void _0024lrd(PlayerBasicInfoDataSectionBase _1)
	{
		base._0024lrd(_1);
		_0024Cgb = _1 as PlayerBasicInfoDataSection;
	}
}
