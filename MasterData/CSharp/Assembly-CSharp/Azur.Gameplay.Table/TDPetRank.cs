using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetRank
{
	public int rowOffset;

	public int petId => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 0);

	public int petGroup => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString petGroupName => Singleton<TableMgr>.Instance.GetLangStr("pet_rank", TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 2));

	public int nextPetId => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> rankBreakthroughItem => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 4));

	public int rankBreakthroughCoin => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 5);

	public int levelNeed => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] evoPerform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 7));

	public int loopFrame => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 8);

	public string evolutionPre => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString evolutionPreVStr => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 9);

	public string evolutionAfterStart => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString evolutionAfterStartVStr => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 10);

	public int pet1Scale => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> pet1Rotation => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 12));

	public int pet2Scale => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> pet2Rotation => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 14));

	public string color1 => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString color1VStr => TDBaseTable<TDPetRankTable, TDPetRank, int>.GetInstance().GetVString(rowOffset, 15);

	public List<List<int>> GetRankBreakthroughItem()
	{
		return rankBreakthroughItem;
	}

	public List<int> GetPet1Rotation()
	{
		return pet1Rotation;
	}

	public List<int> GetPet2Rotation()
	{
		return pet2Rotation;
	}

	public static bool operator ==(TDPetRank left, TDPetRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetRank left, TDPetRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetRank? left, TDPetRank? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDPetRank? left, TDPetRank? right)
	{
		return !(left == right);
	}
}
