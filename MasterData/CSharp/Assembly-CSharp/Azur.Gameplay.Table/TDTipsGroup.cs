using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTipsGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString tips => Singleton<TableMgr>.Instance.GetLangStr("tips_group", TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public int bgType => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] bg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] bg01 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public string material => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString materialVStr => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 6);

	public string loadingtype => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString loadingtypeVStr => TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 7);

	public string[] tipsicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTipsGroupTable, TDTipsGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDTipsGroup left, TDTipsGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTipsGroup left, TDTipsGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTipsGroup? left, TDTipsGroup? right)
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

	public static bool operator !=(TDTipsGroup? left, TDTipsGroup? right)
	{
		return !(left == right);
	}
}
