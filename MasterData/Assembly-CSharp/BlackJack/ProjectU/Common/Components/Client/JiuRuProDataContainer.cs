using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuRuProDataContainer : JiuRuProDataContainerBase, IJiuRuProDataContainer, IJiuRuProDataContainerBase
{
	private JiuRuProDataSection _0024Agb;

	public override void _0024OED(JiuRuProDataSectionBase _1)
	{
		base._0024OED(_1);
		_0024Agb = _1 as JiuRuProDataSection;
	}
}
