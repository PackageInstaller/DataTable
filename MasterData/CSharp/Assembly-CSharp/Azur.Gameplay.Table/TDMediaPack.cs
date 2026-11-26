using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDMediaPack
{
	public int rowOffset;

	public int id => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetInt(rowOffset, 0);

	public string mediaPackName => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString mediaPackNameVStr => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 1);

	public string[] vfxPrefab => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 2));

	public bool vfxHide => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetBool(rowOffset, 3);

	public int vfxTime => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetInt(rowOffset, 4);

	public bool vfxMissle => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetBool(rowOffset, 5);

	public string sfxName => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString sfxNameVStr => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 6);

	public string sfxName3P => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString sfxName3PVStr => TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 7);

	public Dictionary<int, int> sfxConfig => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDMediaPack left, TDMediaPack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMediaPack left, TDMediaPack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMediaPack? left, TDMediaPack? right)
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

	public static bool operator !=(TDMediaPack? left, TDMediaPack? right)
	{
		return !(left == right);
	}
}
