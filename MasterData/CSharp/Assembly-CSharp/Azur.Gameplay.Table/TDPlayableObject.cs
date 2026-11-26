using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPlayableObject
{
	public int rowOffset;

	public long id => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt64(rowOffset, 0);

	public int playableId => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt(rowOffset, 1);

	public int objectId => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt(rowOffset, 2);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetVString(rowOffset, 3));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetVString(rowOffset, 4));

	public int spawnerId => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt(rowOffset, 5);

	public int expandId => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt(rowOffset, 6);

	public Dictionary<string, string> expandParams => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetVString(rowOffset, 7));

	public int isDamageSource => TDBaseTable<TDPlayableObjectTable, TDPlayableObject, long>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDPlayableObject left, TDPlayableObject right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayableObject left, TDPlayableObject right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayableObject? left, TDPlayableObject? right)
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

	public static bool operator !=(TDPlayableObject? left, TDPlayableObject? right)
	{
		return !(left == right);
	}
}
