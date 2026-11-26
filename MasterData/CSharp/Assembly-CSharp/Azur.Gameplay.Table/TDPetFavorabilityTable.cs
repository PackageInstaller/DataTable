using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetFavorabilityTable : TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>
{
	private bool m_IsInited;

	private int m_petFavorLevelMax;

	public static int PetFavorLevelMax
	{
		get
		{
			if (!TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_IsInited)
			{
				TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().EnsureDataParsed();
				TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_petFavorLevelMax = 0;
				foreach (KeyValuePair<int, TDPetFavorability> item in TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance())
				{
					TDPetFavorability value = item.Value;
					if (TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_petFavorLevelMax < value.level)
					{
						TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_petFavorLevelMax = value.level;
					}
				}
				TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_IsInited = true;
			}
			return TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().m_petFavorLevelMax;
		}
	}

	protected override string tableName => "pet_favorability";

	protected override string fingerprint => "95e319cee6cd5efe26888a3beefee504";

	protected override void ClearExtend()
	{
	}

	protected override TDPetFavorability OnGenData(TDPetFavorability data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "level", 0 },
			{ "exp", 1 },
			{ "levelEffect", 2 },
			{ "levelEffectHero", 3 },
			{ "desc", 4 }
		};
	}
}
