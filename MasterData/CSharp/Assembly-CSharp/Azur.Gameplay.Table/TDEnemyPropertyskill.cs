using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDEnemyPropertyskill
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetInt(rowOffset, 0);

	public string propertySkillName => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString propertySkillNameVStr => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 1);

	public string propertySkillDescribe => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString propertySkillDescribeVStr => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 2);

	public string propertySkillIcon => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString propertySkillIconVStr => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetVString(rowOffset, 3);

	public int elementId => TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDEnemyPropertyskill left, TDEnemyPropertyskill right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyPropertyskill left, TDEnemyPropertyskill right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyPropertyskill? left, TDEnemyPropertyskill? right)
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

	public static bool operator !=(TDEnemyPropertyskill? left, TDEnemyPropertyskill? right)
	{
		return !(left == right);
	}
}
