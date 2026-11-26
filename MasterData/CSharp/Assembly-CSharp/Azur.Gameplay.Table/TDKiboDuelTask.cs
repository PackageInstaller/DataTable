using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelTask
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString task => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_task", TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetInstance().GetVString(rowOffset, 1));

	public int completionTimes => TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDKiboDuelTask left, TDKiboDuelTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelTask left, TDKiboDuelTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelTask? left, TDKiboDuelTask? right)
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

	public static bool operator !=(TDKiboDuelTask? left, TDKiboDuelTask? right)
	{
		return !(left == right);
	}
}
