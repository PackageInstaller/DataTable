using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetInterim
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 0);

	public int petId => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_interim", TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 2));

	public int petLevel => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 3);

	public int signatureSkillList => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> skillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<int, int> fPropertyskillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<int, int> breakskillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<int>> fixedSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> dnaList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 9));

	public int petGrade => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 10);

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> homeTalent => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetVString(rowOffset, 12));

	public int feature => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 13);

	public int speed => TDBaseTable<TDPetInterimTable, TDPetInterim, int>.GetInstance().GetInt(rowOffset, 14);

	public List<List<int>> GetParam()
	{
		return param;
	}

	public Dictionary<int, int> GetBreakSkillList()
	{
		return breakskillList;
	}

	public Dictionary<int, int> GetFPropertySkillList()
	{
		return fPropertyskillList;
	}

	public List<int> GetDnaList()
	{
		return dnaList;
	}

	public List<int> GetHomeTalent()
	{
		return homeTalent;
	}

	public static bool operator ==(TDPetInterim left, TDPetInterim right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetInterim left, TDPetInterim right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetInterim? left, TDPetInterim? right)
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

	public static bool operator !=(TDPetInterim? left, TDPetInterim? right)
	{
		return !(left == right);
	}
}
