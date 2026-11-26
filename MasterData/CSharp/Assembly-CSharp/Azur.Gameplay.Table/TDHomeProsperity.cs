using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeProsperity
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetInt(rowOffset, 0);

	public int prosperity => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetInt(rowOffset, 1);

	public string reward => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardVStr => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetVString(rowOffset, 2);

	public string icon => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString iconVStr => TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("home_prosperity", TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDHomeProsperity left, TDHomeProsperity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeProsperity left, TDHomeProsperity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeProsperity? left, TDHomeProsperity? right)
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

	public static bool operator !=(TDHomeProsperity? left, TDHomeProsperity? right)
	{
		return !(left == right);
	}
}
