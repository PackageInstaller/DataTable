using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExploreOculusArea
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString instructions => Singleton<TableMgr>.Instance.GetLangStr("explore_oculus_area", TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().GetVString(rowOffset, 1));

	public int regionid => TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDExploreOculusArea left, TDExploreOculusArea right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreOculusArea left, TDExploreOculusArea right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreOculusArea? left, TDExploreOculusArea? right)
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

	public static bool operator !=(TDExploreOculusArea? left, TDExploreOculusArea? right)
	{
		return !(left == right);
	}
}
