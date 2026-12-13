using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbysslChallengeDataContainer : AbysslChallengeDataContainerBase, IAbysslChallengeDataContainer, IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSection _0024ODb;

	public override void _0024vzd(AbysslChallengeDataSectionBase _1)
	{
		base._0024vzd(_1);
		_0024ODb = _1 as AbysslChallengeDataSection;
	}
}
