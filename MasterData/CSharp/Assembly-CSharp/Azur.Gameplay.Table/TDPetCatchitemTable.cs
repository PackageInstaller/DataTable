using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetCatchitemTable : TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>
{
	public List<TDPetCatchitem> petCatchitems;

	protected override string tableName => "pet_catchitem";

	protected override string fingerprint => "0d645b5d8890cbf339b2f8d05c8be3de";

	public static TDPetCatchitem GetPetCatchitem(int type)
	{
		return TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(type);
	}

	public static List<TDPetCatchitem> GetAllPetCatchitems()
	{
		TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().petCatchitems == null)
		{
			TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().petCatchitems = new List<TDPetCatchitem>();
			foreach (KeyValuePair<int, TDPetCatchitem> item in TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance())
			{
				TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().petCatchitems.Add(item.Value);
			}
		}
		return TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().petCatchitems;
	}

	protected override void ClearExtend()
	{
		petCatchitems = null;
	}

	protected override TDPetCatchitem OnGenData(TDPetCatchitem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(31)
		{
			{ "type", 0 },
			{ "rarityOrder", 1 },
			{ "isFixed", 2 },
			{ "fixedValue", 3 },
			{ "catchModulus", 4 },
			{ "highvalue", 5 },
			{ "cardBgImg", 6 },
			{ "StarColorProb", 7 },
			{ "StarColorParam", 8 },
			{ "colorParam", 9 },
			{ "normalStartNum", 10 },
			{ "eliteStartNum", 11 },
			{ "bossStartNum", 12 },
			{ "normalUpRate", 13 },
			{ "eliteUpRate", 14 },
			{ "bossUpRate", 15 },
			{ "normalGuaranteeNum", 16 },
			{ "eliteGuaranteeNum", 17 },
			{ "bossGuaranteeNum", 18 },
			{ "catchCardEffectMediaPackName", 19 },
			{ "catchBulletEffectMediaPackName", 20 },
			{ "catchBulletEffectAudioPackName", 21 },
			{ "catchBulletHitEffectMediaPackName", 22 },
			{ "catchBulletHitEffectAudioPackName", 23 },
			{ "catchBulletEffectBackMediaPackName", 24 },
			{ "catchStarlinkCatchMediaPackName", 25 },
			{ "catchStarlinkBurstMediaPackName", 26 },
			{ "catchStarlinkWaitingMediaPackName", 27 },
			{ "catchStarlinkVictoryMediaPackName", 28 },
			{ "catchStarlinkDefeatMediaPackName", 29 },
			{ "catchStarlinkVictoryFadeMediaPackName", 30 }
		};
	}
}
