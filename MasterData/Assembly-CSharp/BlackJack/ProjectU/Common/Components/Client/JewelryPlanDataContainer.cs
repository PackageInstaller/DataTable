using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class JewelryPlanDataContainer : JewelryPlanDataContainerBase, IJewelryPlanDataContainer, IJewelryPlanDataContainerBase
{
	private JewelryPlanDataSection _0024ceb;

	public override void _0024QZd(JewelryPlanDataSectionBase _1)
	{
		base._0024QZd(_1);
		_0024ceb = (JewelryPlanDataSection)_1;
	}
}
