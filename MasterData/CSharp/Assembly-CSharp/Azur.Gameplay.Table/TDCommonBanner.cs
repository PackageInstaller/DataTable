using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonBanner
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_banner", TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetVString(rowOffset, 1));

	public int order => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetVString(rowOffset, 3));

	public int show => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetInt(rowOffset, 4);

	public int type => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetInt(rowOffset, 5);

	public string param => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString paramVStr => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetVString(rowOffset, 6);

	public int timelimitId => TDBaseTable<TDCommonBannerTable, TDCommonBanner, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDCommonBanner left, TDCommonBanner right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonBanner left, TDCommonBanner right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonBanner? left, TDCommonBanner? right)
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

	public static bool operator !=(TDCommonBanner? left, TDCommonBanner? right)
	{
		return !(left == right);
	}
}
