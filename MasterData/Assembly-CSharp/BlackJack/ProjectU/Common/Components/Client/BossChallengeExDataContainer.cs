using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeExDataContainer : BossChallengeExDataContainerBase, IBossChallengeExDataContainer, IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSection _0024PFb;

	public override void _0024YeD(BossChallengeExDataSectionBase _1)
	{
		base._0024YeD(_1);
		_0024PFb = _1 as BossChallengeExDataSection;
	}
}
