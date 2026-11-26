using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDProfileImageOffset
{
	public int rowOffset;

	public string id => TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString idVStr => TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 0);

	public string resPath => TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString resPathVStr => TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 1);

	public int type => TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetInt(rowOffset, 2);

	public List<float> offsetPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 3));

	public List<float> offsetScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 4));

	public List<float> distance => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDProfileImageOffset left, TDProfileImageOffset right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProfileImageOffset left, TDProfileImageOffset right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProfileImageOffset? left, TDProfileImageOffset? right)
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

	public static bool operator !=(TDProfileImageOffset? left, TDProfileImageOffset? right)
	{
		return !(left == right);
	}
}
