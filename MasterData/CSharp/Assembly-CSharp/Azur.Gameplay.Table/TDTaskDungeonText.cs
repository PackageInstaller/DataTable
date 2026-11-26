using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskDungeonText
{
	public int rowOffset;

	public int dungeonId => TDBaseTable<TDTaskDungeonTextTable, TDTaskDungeonText, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString uiText => Singleton<TableMgr>.Instance.GetLangStr("task_dungeon_text", TDBaseTable<TDTaskDungeonTextTable, TDTaskDungeonText, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDTaskDungeonText left, TDTaskDungeonText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskDungeonText left, TDTaskDungeonText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskDungeonText? left, TDTaskDungeonText? right)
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

	public static bool operator !=(TDTaskDungeonText? left, TDTaskDungeonText? right)
	{
		return !(left == right);
	}
}
