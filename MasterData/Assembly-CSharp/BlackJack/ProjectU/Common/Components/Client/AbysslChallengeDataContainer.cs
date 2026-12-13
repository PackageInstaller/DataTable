using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbysslChallengeDataContainer : AbysslChallengeDataContainerBase, IAbysslChallengeDataContainer, IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSection _0024MFb;

	public override void _0024SeD(AbysslChallengeDataSectionBase _1)
	{
		base._0024SeD(_1);
		_0024MFb = _1 as AbysslChallengeDataSection;
	}
}
