using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSituationObjects
{
	public int rowOffset;

	public int id => TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString objectsName => Singleton<TableMgr>.Instance.GetLangStr("situation_objects", TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetVString(rowOffset, 1));

	public string objResource => TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString objResourceVStr => TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] objIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetVString(rowOffset, 3));

	public int unlock => TDBaseTable<TDSituationObjectsTable, TDSituationObjects, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDSituationObjects left, TDSituationObjects right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSituationObjects left, TDSituationObjects right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSituationObjects? left, TDSituationObjects? right)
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

	public static bool operator !=(TDSituationObjects? left, TDSituationObjects? right)
	{
		return !(left == right);
	}
}
