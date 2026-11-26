using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDEscBackground
{
	public int rowOffset;

	public int id => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 0);

	public int resType => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("esc_background", TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 2));

	public int showType => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 3);

	public int heroId => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 4);

	public int soulEssenceId => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 5);

	public int skinId => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 6);

	public int backgroundHeroId => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 7);

	public int quality => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 8);

	public string storyUsm => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString storyUsmVStr => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 9);

	public int kiboId => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 10);

	public string illustName => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString illustNameVStr => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 11);

	public int spineCount => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 12);

	public int resourceType => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 13);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 14));

	public string unlockCondi => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString unlockCondiVStr => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 15);

	public int timelimit => TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetInt(rowOffset, 16);

	public string[] backgroundType => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance().GetVString(rowOffset, 17));

	public static bool operator ==(TDEscBackground left, TDEscBackground right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEscBackground left, TDEscBackground right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEscBackground? left, TDEscBackground? right)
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

	public static bool operator !=(TDEscBackground? left, TDEscBackground? right)
	{
		return !(left == right);
	}
}
