namespace Azur.Gameplay.Table;

public struct TDKiboDuelSkill
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelSkillTable, TDKiboDuelSkill, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillId => TDBaseTable<TDKiboDuelSkillTable, TDKiboDuelSkill, int>.GetInstance().GetInt(rowOffset, 1);

	public bool defaultSkill => TDBaseTable<TDKiboDuelSkillTable, TDKiboDuelSkill, int>.GetInstance().GetBool(rowOffset, 2);

	public static bool operator ==(TDKiboDuelSkill left, TDKiboDuelSkill right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelSkill left, TDKiboDuelSkill right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelSkill? left, TDKiboDuelSkill? right)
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

	public static bool operator !=(TDKiboDuelSkill? left, TDKiboDuelSkill? right)
	{
		return !(left == right);
	}
}
