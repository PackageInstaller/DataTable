using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGuideIcon
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetInt(rowOffset, 0);

	public string keycode => TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString keycodeVStr => TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString disName => Singleton<TableMgr>.Instance.GetLangStr("guide_icon", TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] holdIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDGuideIcon left, TDGuideIcon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideIcon left, TDGuideIcon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideIcon? left, TDGuideIcon? right)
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

	public static bool operator !=(TDGuideIcon? left, TDGuideIcon? right)
	{
		return !(left == right);
	}
}
