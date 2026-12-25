using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeExDataContainer : BossChallengeExDataContainerBase, IBossChallengeExDataContainer, IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSection _0024ngb;

	public override void _0024AFD(BossChallengeExDataSectionBase p1)
	{
		base._0024AFD(p1);
		_0024ngb = p1 as BossChallengeExDataSection;
	}
}
