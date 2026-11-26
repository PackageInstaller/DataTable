using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSocialWhell
{
	public int rowOffset;

	public int id => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("social_whell", TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 2));

	public string resource => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString resourceVStr => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 3);

	public int lock_type => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetInt(rowOffset, 4);

	public string icon => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString iconVStr => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 5);

	public string unlock => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockVStr => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetVString(rowOffset, 6);

	public int state => TDBaseTable<TDSocialWhellTable, TDSocialWhell, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDSocialWhell left, TDSocialWhell right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSocialWhell left, TDSocialWhell right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSocialWhell? left, TDSocialWhell? right)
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

	public static bool operator !=(TDSocialWhell? left, TDSocialWhell? right)
	{
		return !(left == right);
	}
}
