using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMood
{
	public int rowOffset;

	public int id => TDBaseTable<TDMoodTable, TDMood, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("mood", TDBaseTable<TDMoodTable, TDMood, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMoodTable, TDMood, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDMood left, TDMood right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMood left, TDMood right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMood? left, TDMood? right)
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

	public static bool operator !=(TDMood? left, TDMood? right)
	{
		return !(left == right);
	}
}
