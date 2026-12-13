using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeDataContainer : BossChallengeDataContainerBase, IBossChallengeDataContainer, IBossChallengeDataContainerBase
{
	private BossChallengeDataSection _0024pFb;

	public override void _0024yeD(BossChallengeDataSectionBase _1)
	{
		base._0024yeD(_1);
		_0024pFb = _1 as BossChallengeDataSection;
	}

	public BossChallengeEntryInfo _0024XeD(int _1)
	{
		return _0024pFb._0024yuc(_1);
	}
}
