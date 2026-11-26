using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDIconographyTask
{
	public int rowOffset;

	public int id => TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetInt(rowOffset, 0);

	public int nextTaskId => TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString taskname => Singleton<TableMgr>.Instance.GetLangStr("iconography_task", TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString taskdesc => Singleton<TableMgr>.Instance.GetLangStr("iconography_task", TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetVString(rowOffset, 3));

	public int taskAward => TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetInt(rowOffset, 4);

	public string taskcondition => TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString taskconditionVStr => TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDIconographyTask left, TDIconographyTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIconographyTask left, TDIconographyTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIconographyTask? left, TDIconographyTask? right)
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

	public static bool operator !=(TDIconographyTask? left, TDIconographyTask? right)
	{
		return !(left == right);
	}
}
