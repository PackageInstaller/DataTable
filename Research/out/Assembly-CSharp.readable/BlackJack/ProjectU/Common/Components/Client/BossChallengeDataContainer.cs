using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeDataContainer : BossChallengeDataContainerBase, IBossChallengeDataContainer, IBossChallengeDataContainerBase
{
	private BossChallengeDataSection _0024Mgb;

	public override void _0024aFD(BossChallengeDataSectionBase p1)
	{
		base._0024aFD(p1);
		_0024Mgb = p1 as BossChallengeDataSection;
	}

	public BossChallengeEntryInfo _0024ZfD(int p1)
	{
		return _0024Mgb._0024tvc(p1);
	}
}
