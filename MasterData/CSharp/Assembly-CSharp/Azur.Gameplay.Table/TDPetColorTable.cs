using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDPetColorTable : TDBaseTable<TDPetColorTable, TDPetColor, int>
{
	private readonly Dictionary<int, int> m_StarcolorIdToId = new Dictionary<int, int>();

	protected override string tableName => "pet_color";

	protected override string fingerprint => "7b6e0e4d0a353e8bd58a758a5dda63e7";

	public static TDPetColor GetPetColorData(int colorfulId)
	{
		if (colorfulId <= 0)
		{
			return default;
		}
		TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDPetColorTable, TDPetColor, int>.GetInstance().m_StarcolorIdToId.TryGetValue(colorfulId, out var value))
		{
			return TDBaseTable<TDPetColorTable, TDPetColor, int>.GetData(value);
		}
		return default;
	}

	protected override void CompleteRowAdd(TDPetColor tdData)
	{
		int starcolorId = tdData.starcolorId;
		if (starcolorId <= 0)
		{
			MJLog.LogError("TDPetColor: {0} - starcolorId不合法: {1}", tdData.id, starcolorId, ELogModule.Config);
		}
		else if (!m_StarcolorIdToId.TryAdd(starcolorId, tdData.id))
		{
			MJLog.LogError("PetColor表的starcolorId有重复：{0}", starcolorId, ELogModule.Config);
		}
	}

	protected override TDPetColor OnGenData(TDPetColor data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "starcolorId", 1 },
			{ "configId", 2 },
			{ "colorRgb1", 3 },
			{ "colorRgb2", 4 },
			{ "colorHsv", 5 },
			{ "FlowHsv", 6 },
			{ "tintColor", 7 },
			{ "tintRange", 8 },
			{ "rimPower", 9 }
		};
	}
}
