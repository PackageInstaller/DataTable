using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuRuProDataContainer : JiuRuProDataContainerBase, IJiuRuProDataContainer, IJiuRuProDataContainerBase
{
	private JiuRuProDataSection _0024Ceb;

	public override void _0024rZd(JiuRuProDataSectionBase _1)
	{
		base._0024rZd(_1);
		_0024Ceb = _1 as JiuRuProDataSection;
	}
}
