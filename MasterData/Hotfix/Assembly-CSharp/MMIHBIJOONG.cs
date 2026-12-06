using System.Collections.Generic;

public static class MMIHBIJOONG
{
	private static Dictionary<NIHDAEAFJCK, uint> HNIBOPBOAIE = new Dictionary<NIHDAEAFJCK, uint> { 
	{
		NIHDAEAFJCK.DzExplorationVal,
		62006u
	} };

	public static uint GMBACJEEACH(NIHDAEAFJCK GOCNNGIMMGI)
	{
		if (!HNIBOPBOAIE.TryGetValue(GOCNNGIMMGI, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} can not to itemID", GOCNNGIMMGI);
		}
		return value;
	}
}
