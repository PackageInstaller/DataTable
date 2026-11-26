using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelNpcLevelGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> levelGroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] npcHeadIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] kiboDuelNpc => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public int area => TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public List<LangString> npcTitle => Singleton<TableMgr>.Instance.GetListLangStr("kibo_duel_npc_level_group", TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDKiboDuelNpcLevelGroup left, TDKiboDuelNpcLevelGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelNpcLevelGroup left, TDKiboDuelNpcLevelGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelNpcLevelGroup? left, TDKiboDuelNpcLevelGroup? right)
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

	public static bool operator !=(TDKiboDuelNpcLevelGroup? left, TDKiboDuelNpcLevelGroup? right)
	{
		return !(left == right);
	}
}
