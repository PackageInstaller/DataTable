using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetSkill
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetInt(rowOffset, 0);

	public int petId => TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetInt(rowOffset, 1);

	public int petLevel => TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetInt(rowOffset, 2);

	public int skillLevel => TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> skillAdd => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> skillReduce => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDPetSkill left, TDPetSkill right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetSkill left, TDPetSkill right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetSkill? left, TDPetSkill? right)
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

	public static bool operator !=(TDPetSkill? left, TDPetSkill? right)
	{
		return !(left == right);
	}
}
