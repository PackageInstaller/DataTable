using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbysslChallengeDataContainer : AbysslChallengeDataContainerBase, IAbysslChallengeDataContainer, IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSection _0024kgb;

	public override void _0024UfD(AbysslChallengeDataSectionBase p1)
	{
		base._0024UfD(p1);
		_0024kgb = p1 as AbysslChallengeDataSection;
	}
}
