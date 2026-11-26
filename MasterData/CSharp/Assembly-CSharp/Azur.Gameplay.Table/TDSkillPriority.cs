namespace Azur.Gameplay.Table;

public struct TDSkillPriority
{
	public int rowOffset;

	public int skillId => TDBaseTable<TDSkillPriorityTable, TDSkillPriority, int>.GetInstance().GetInt(rowOffset, 0);

	public float priority => TDBaseTable<TDSkillPriorityTable, TDSkillPriority, int>.GetInstance().GetFloat(rowOffset, 1);

	public static bool operator ==(TDSkillPriority left, TDSkillPriority right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillPriority left, TDSkillPriority right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillPriority? left, TDSkillPriority? right)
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

	public static bool operator !=(TDSkillPriority? left, TDSkillPriority? right)
	{
		return !(left == right);
	}
}
