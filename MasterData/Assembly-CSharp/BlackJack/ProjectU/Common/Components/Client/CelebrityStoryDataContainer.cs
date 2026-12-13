using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CelebrityStoryDataContainer : CelebrityStoryDataContainerBase, ICelebrityStoryDataContainer, ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSection _0024RFb;

	public override void _0024AED(CelebrityStoryDataSectionBase _1)
	{
		base._0024AED(_1);
		_0024RFb = _1 as CelebrityStoryDataSection;
	}
}
