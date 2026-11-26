using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivityPlay
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_activity_play", TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 1));

	public int activityid => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetInt(rowOffset, 2);

	public int sortId => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString introduce => Singleton<TableMgr>.Instance.GetLangStr("game_activity_play", TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 4));

	public int dungeonId => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetInt(rowOffset, 5);

	public string taskShow => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString taskShowVStr => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 6);

	public string taskUnlock => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString taskUnlockVStr => TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDGameActivityPlay left, TDGameActivityPlay right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivityPlay left, TDGameActivityPlay right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivityPlay? left, TDGameActivityPlay? right)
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

	public static bool operator !=(TDGameActivityPlay? left, TDGameActivityPlay? right)
	{
		return !(left == right);
	}
}
