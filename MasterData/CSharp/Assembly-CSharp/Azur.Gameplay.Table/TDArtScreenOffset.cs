using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDArtScreenOffset
{
	public int rowOffset;

	public int id => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetInt(rowOffset, 0);

	public string path => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString pathVStr => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetVString(rowOffset, 1);

	public int type => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetInt(rowOffset, 2);

	public List<string> uipages => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetVString(rowOffset, 3));

	public int screentype => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetInt(rowOffset, 4);

	public int offset_y => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetInt(rowOffset, 5);

	public int offset_x => TDBaseTable<TDArtScreenOffsetTable, TDArtScreenOffset, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDArtScreenOffset left, TDArtScreenOffset right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDArtScreenOffset left, TDArtScreenOffset right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDArtScreenOffset? left, TDArtScreenOffset? right)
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

	public static bool operator !=(TDArtScreenOffset? left, TDArtScreenOffset? right)
	{
		return !(left == right);
	}
}
