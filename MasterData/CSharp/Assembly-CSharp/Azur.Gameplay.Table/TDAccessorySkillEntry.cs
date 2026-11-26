namespace Azur.Gameplay.Table;

public struct TDAccessorySkillEntry
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 1);

	public int subAttrId => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 2);

	public int star => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 3);

	public int skillId => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 4);

	public int skillLv => TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDAccessorySkillEntry left, TDAccessorySkillEntry right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySkillEntry left, TDAccessorySkillEntry right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySkillEntry? left, TDAccessorySkillEntry? right)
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

	public static bool operator !=(TDAccessorySkillEntry? left, TDAccessorySkillEntry? right)
	{
		return !(left == right);
	}
}
