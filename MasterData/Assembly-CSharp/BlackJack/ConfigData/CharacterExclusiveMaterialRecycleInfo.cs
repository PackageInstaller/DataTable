using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class CharacterExclusiveMaterialRecycleInfo
{
	public int MaterialItemId { get; set; }

	public List<int> CharIdList { get; set; }

	public int RecycleItemId { get; set; }

	public int RecycleMailId { get; set; }
}
