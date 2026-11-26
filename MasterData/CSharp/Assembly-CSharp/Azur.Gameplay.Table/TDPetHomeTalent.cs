using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetHomeTalent
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 0);

	public int sizeType => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> laborType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> laborScoreLimit => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> laborScoreUpperLimit => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> talentGroupId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 5));

	public List<List<int>> croplandTalentRadius => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<int, int> homeSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 7));

	public Dictionary<int, int> homeNormalSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> homePetRestSkill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> homePetRunSkill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> farmProducts => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 11));

	public int satietyScore => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 12);

	public int waterSpeed => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 13);

	public int feedSpeed => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 14);

	public int moveSpeed => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 15);

	public bool isRecommend => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetBool(rowOffset, 16);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetVString(rowOffset, 17));

	public int farm_exp => TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetInstance().GetInt(rowOffset, 18);

	public List<List<int>> GetCroplandTalentRadius()
	{
		return croplandTalentRadius;
	}

	public Dictionary<int, int> GetHomeSkillList()
	{
		return homeSkillList;
	}

	public Dictionary<int, int> GetHomeNormalSkillList()
	{
		return homeNormalSkillList;
	}

	public List<LaborConfigInfo> GetLaborConfigInfoList()
	{
		if (!Singleton<TableMgr>.Instance.TryGetObj(rowOffset, 0, out var obj))
		{
			List<LaborConfigInfo> list = new List<LaborConfigInfo>();
			foreach (int item in laborType)
			{
				LaborConfigInfo laborConfigInfo = new LaborConfigInfo();
				laborConfigInfo.laborTypeId = item;
				list.Add(laborConfigInfo);
			}
			obj = list;
		}
		return obj as List<LaborConfigInfo>;
	}

	public static bool operator ==(TDPetHomeTalent left, TDPetHomeTalent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetHomeTalent left, TDPetHomeTalent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetHomeTalent? left, TDPetHomeTalent? right)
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

	public static bool operator !=(TDPetHomeTalent? left, TDPetHomeTalent? right)
	{
		return !(left == right);
	}
}
