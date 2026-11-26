using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldPosPath
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 2);

	public int areaType => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 3);

	public List<float> posPoint => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 4));

	public List<float> posRot => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> areaPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 6));

	public string vertices => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString verticesVStr => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 7);

	public string pathPoint => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString pathPointVStr => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetVString(rowOffset, 8);

	public int group => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 9);

	public int index => TDBaseTable<TDWorldPosPathTable, TDWorldPosPath, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDWorldPosPath left, TDWorldPosPath right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldPosPath left, TDWorldPosPath right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldPosPath? left, TDWorldPosPath? right)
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

	public static bool operator !=(TDWorldPosPath? left, TDWorldPosPath? right)
	{
		return !(left == right);
	}
}
