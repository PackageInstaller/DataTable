using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BossChallengeDataContainer : BossChallengeDataContainerBase, IBossChallengeDataContainer, IBossChallengeDataContainerBase
{
	private BossChallengeDataSection _0024rDb;

	public override void _0024AZd(BossChallengeDataSectionBase _1)
	{
		base._0024AZd(_1);
		_0024rDb = _1 as BossChallengeDataSection;
	}

	public BossChallengeEntryInfo _0024aZd(int _1)
	{
		return _0024rDb._0024dqc(_1);
	}
}
