using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CelebrityStoryDataContainer : CelebrityStoryDataContainerBase, ICelebrityStoryDataContainer, ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSection _0024pgb;

	public override void _0024CFD(CelebrityStoryDataSectionBase p1)
	{
		base._0024CFD(p1);
		_0024pgb = p1 as CelebrityStoryDataSection;
	}
}
