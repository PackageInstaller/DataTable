using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAudioPack
{
	public int rowOffset;

	public int id => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetInt(rowOffset, 0);

	public string sfxName => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString sfxNameVStr => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetVString(rowOffset, 1);

	public string sfxName3P => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString sfxName3PVStr => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetVString(rowOffset, 2);

	public int cd => TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetInt(rowOffset, 3);

	public Dictionary<int, int> sfxConfig => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDAudioPack left, TDAudioPack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAudioPack left, TDAudioPack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAudioPack? left, TDAudioPack? right)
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

	public static bool operator !=(TDAudioPack? left, TDAudioPack? right)
	{
		return !(left == right);
	}
}
