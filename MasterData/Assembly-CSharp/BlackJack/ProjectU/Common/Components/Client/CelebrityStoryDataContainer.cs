using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CelebrityStoryDataContainer : CelebrityStoryDataContainerBase, ICelebrityStoryDataContainer, ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSection _0024TDb;

	public override void _0024dZd(CelebrityStoryDataSectionBase _1)
	{
		base._0024dZd(_1);
		_0024TDb = _1 as CelebrityStoryDataSection;
	}
}
