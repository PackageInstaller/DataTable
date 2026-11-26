using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetCustomized
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 1);

	public int petId => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 2);

	public int builderRule => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> petAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 4));

	public bool isRelease => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetBool(rowOffset, 5);

	public List<List<int>> starColorParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 6));

	public List<List<int>> colorParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 7));

	public int petskin => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 8);

	public int lightParam => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 9);

	public int skillCountType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 10);

	public Dictionary<int, int> skillCount => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 11));

	public int starsoul_group => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 12);

	public int starsoul_node => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 13);

	public int talentDnaType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 14);

	public int talentDna => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 15);

	public int dnaType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 16);

	public List<int> dna => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 17));

	public int skillType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 18);

	public Dictionary<int, int> breakSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 19));

	public List<List<int>> signatureSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 20));

	public List<List<int>> skillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 21));

	public int laborScoreType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 22);

	public List<int> laborScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetVString(rowOffset, 23));

	public int homeTalent => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 24);

	public int mountType => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 25);

	public int mountSpeed => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 26);

	public int starlinkCard => TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().GetInt(rowOffset, 27);

	public static bool operator ==(TDPetCustomized left, TDPetCustomized right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetCustomized left, TDPetCustomized right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetCustomized? left, TDPetCustomized? right)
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

	public static bool operator !=(TDPetCustomized? left, TDPetCustomized? right)
	{
		return !(left == right);
	}
}
