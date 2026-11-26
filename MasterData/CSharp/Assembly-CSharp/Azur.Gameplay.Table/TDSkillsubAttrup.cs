using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSkillsubAttrup
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetInstance().GetInt(rowOffset, 0);

	public string attributeList => TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString attributeListVStr => TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDSkillsubAttrup left, TDSkillsubAttrup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillsubAttrup left, TDSkillsubAttrup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillsubAttrup? left, TDSkillsubAttrup? right)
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

	public static bool operator !=(TDSkillsubAttrup? left, TDSkillsubAttrup? right)
	{
		return !(left == right);
	}
}
