using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuRuProDataContainer : JiuRuProDataContainerBase, IJiuRuProDataContainer, IJiuRuProDataContainerBase
{
	private JiuRuProDataSection _0024ygb;

	public override void _0024QFD(JiuRuProDataSectionBase p1)
	{
		base._0024QFD(p1);
		_0024ygb = p1 as JiuRuProDataSection;
	}
}
