using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSocialWheel
{
	public int rowOffset;

	public int id => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("social_wheel", TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 2));

	public string action => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString actionVStr => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] social_emotion => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 4));

	public int lock_type => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 6));

	public string unlock => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString unlockVStr => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetVString(rowOffset, 7);

	public int state => TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDSocialWheel left, TDSocialWheel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSocialWheel left, TDSocialWheel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSocialWheel? left, TDSocialWheel? right)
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

	public static bool operator !=(TDSocialWheel? left, TDSocialWheel? right)
	{
		return !(left == right);
	}
}
