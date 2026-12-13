using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PlayerBasicInfoDataContainer : PlayerBasicInfoDataContainerBase, IPlayerBasicInfoDataContainer, IPlayerBasicInfoDataContainerBase
{
	private PlayerBasicInfoDataSection _0024Eeb;

	public override void _0024hMd(PlayerBasicInfoDataSectionBase _1)
	{
		base._0024hMd(_1);
		_0024Eeb = _1 as PlayerBasicInfoDataSection;
	}
}
