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

	public TravelSnapshot(int _1, int[] _1, int[] _1)
	{
		City = _1;
		Chars = _1;
		Foods = _1;
		GenerateTimestamp();
	}

	public TravelSnapshot(HomeTravelHistoryInfo _1)
	{
		City = _1.CityId;
		Chars = _1.CharacterIds.ToArray();
		Foods = _1.FoodIds.ToArray();
		GenerateTimestamp();
	}

	private void GenerateTimestamp()
	{
		TS = GameStaticVar.playerContext.GetCurrServerTime().ToFileTimeUtc();
	}
}
