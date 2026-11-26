using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldBorthpos
{
	public int rowOffset;

	public Vector3 birthPoint => borthPoint.ToVec3();

	public IReadOnlyList<float> BirthPointList => borthPoint;

	public int id => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_borthpos", TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetVString(rowOffset, 1));

	public int cityId => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 3);

	public int mainPoint => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 4);

	public int lockPoint => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 5);

	public List<float> borthPoint => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetVString(rowOffset, 6));

	public int aoiCenterPos => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 7);

	public int checkpointType => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 8);

	public int priority => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 9);

	public int distance => TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetInstance().GetInt(rowOffset, 10);

	public Vector3 GetPosition()
	{
		IReadOnlyList<float> birthPointList = BirthPointList;
		return new Vector3(birthPointList.get_Item(0), birthPointList.get_Item(1), birthPointList.get_Item(2));
	}

	public Vector3 GetRotation()
	{
		IReadOnlyList<float> birthPointList = BirthPointList;
		return new Vector3(birthPointList.get_Item(3), birthPointList.get_Item(4), birthPointList.get_Item(5));
	}

	public bool GetIsLockPoint()
	{
		return lockPoint == 1;
	}

	public bool IsDisplayPoint()
	{
		return type == 3;
	}

	public static bool operator ==(TDWorldBorthpos left, TDWorldBorthpos right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBorthpos left, TDWorldBorthpos right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBorthpos? left, TDWorldBorthpos? right)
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

	public static bool operator !=(TDWorldBorthpos? left, TDWorldBorthpos? right)
	{
		return !(left == right);
	}
}
