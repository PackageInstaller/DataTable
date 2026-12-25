using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class JewelryPlanDataContainer : JewelryPlanDataContainerBase, IJewelryPlanDataContainer, IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSection _0024Xgb;

	public override void _0024qFD(JewelryPlanDataSectionBase p1)
	{
		base._0024qFD(p1);
		_0024Xgb = (JewelryPlanDataSection)p1;
	}
}
