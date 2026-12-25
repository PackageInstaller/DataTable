using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PlayerBasicInfoDataContainer : PlayerBasicInfoDataContainerBase, IPlayerBasicInfoDataContainer, IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSection _0024aGb;

	public override void _0024nsd(PlayerBasicInfoDataSectionBase p1)
	{
		base._0024nsd(p1);
		_0024aGb = p1 as PlayerBasicInfoDataSection;
	}
}
