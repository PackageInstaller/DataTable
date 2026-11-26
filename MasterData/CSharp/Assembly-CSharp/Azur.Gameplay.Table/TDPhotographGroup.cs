using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotographGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("photograph_group", TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int show => TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] tabIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public int order => TDBaseTable<TDPhotographGroupTable, TDPhotographGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDPhotographGroup left, TDPhotographGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotographGroup left, TDPhotographGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotographGroup? left, TDPhotographGroup? right)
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

	public static bool operator !=(TDPhotographGroup? left, TDPhotographGroup? right)
	{
		return !(left == right);
	}
}
