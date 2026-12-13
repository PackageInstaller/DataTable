using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeExDataContainer : BossChallengeExDataContainerBase, IBossChallengeExDataContainer, IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSection _0024RDb;

	public override void _0024bZd(BossChallengeExDataSectionBase _1)
	{
		base._0024bZd(_1);
		_0024RDb = _1 as BossChallengeExDataSection;
	}
}
