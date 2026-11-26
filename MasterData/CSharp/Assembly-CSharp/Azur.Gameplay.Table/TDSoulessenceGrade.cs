namespace Azur.Gameplay.Table;

public struct TDSoulessenceGrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int soulessenceId => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int subSkillId => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 2);

	public int grade => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 3);

	public int skillId => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 4);

	public int skillLv => TDBaseTable<TDSoulessenceGradeTable, TDSoulessenceGrade, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDSoulessenceGrade left, TDSoulessenceGrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoulessenceGrade left, TDSoulessenceGrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoulessenceGrade? left, TDSoulessenceGrade? right)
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

	public static bool operator !=(TDSoulessenceGrade? left, TDSoulessenceGrade? right)
	{
		return !(left == right);
	}
}
