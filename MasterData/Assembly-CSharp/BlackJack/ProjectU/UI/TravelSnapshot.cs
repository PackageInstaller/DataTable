using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class TravelSnapshot
{
	public int City;

	public int[] Chars;

	public int[] Foods;

	public long TS;

	public TravelSnapshot()
	{
	}

	public TravelSnapshot(int p1, int[] p2, int[] p3)
	{
		City = p1;
		Chars = p2;
		Foods = p3;
		GenerateTimestamp();
	}

	public TravelSnapshot(HomeTravelHistoryInfo p1)
	{
		City = p1.CityId;
		Chars = p1.CharacterIds.ToArray();
		Foods = p1.FoodIds.ToArray();
		GenerateTimestamp();
	}

	private void GenerateTimestamp()
	{
		TS = GameStaticVar.playerContext.GetCurrServerTime().ToFileTimeUtc();
	}
}
