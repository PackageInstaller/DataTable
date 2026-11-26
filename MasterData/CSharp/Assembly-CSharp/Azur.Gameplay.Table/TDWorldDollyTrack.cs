using System.Collections.Generic;
using System.Numerics;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public struct TDWorldDollyTrack
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetInt(rowOffset, 0);

	public float speed => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetFloat(rowOffset, 1);

	public int loop => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetInt(rowOffset, 2);

	public int positionUnits => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetInt(rowOffset, 3);

	public int immediately => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetInt(rowOffset, 4);

	public int autoDolly => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetInt(rowOffset, 5);

	public string waypoints => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString waypointsVStr => TDBaseTable<TDWorldDollyTrackTable, TDWorldDollyTrack, int>.GetInstance().GetVString(rowOffset, 6);

	public Vector4[] GetWaypoints()
	{
		List<List<float>> retList = null;
		waypoints.ToListList(ref retList);
		Vector4[] array = new Vector4[retList.Count];
		for (int i = 0; i < array.Length; i++)
		{
			List<float> pointArr = retList.get_Item(i);
			array[i] = ConvertPoint(pointArr);
		}
		return array;
	}

	private Vector4 ConvertPoint(List<float> pointArr)
	{
		int count = pointArr.Count;
		return new Vector4((count > 0) ? pointArr.get_Item(0) : 0f, (count > 1) ? pointArr.get_Item(1) : 0f, (count > 2) ? pointArr.get_Item(2) : 0f, (count > 3) ? pointArr.get_Item(3) : 0f);
	}

	public static bool operator ==(TDWorldDollyTrack left, TDWorldDollyTrack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDollyTrack left, TDWorldDollyTrack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDollyTrack? left, TDWorldDollyTrack? right)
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

	public static bool operator !=(TDWorldDollyTrack? left, TDWorldDollyTrack? right)
	{
		return !(left == right);
	}
}
