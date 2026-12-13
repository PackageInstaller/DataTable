using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class JewelryPlanDataContainer : JewelryPlanDataContainerBase, IJewelryPlanDataContainer, IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSection _0024agb;

	public override void _0024oED(JewelryPlanDataSectionBase _1)
	{
		base._0024oED(_1);
		_0024agb = (JewelryPlanDataSection)_1;
	}
}
