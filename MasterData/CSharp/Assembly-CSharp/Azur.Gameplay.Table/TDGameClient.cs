using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDGameClient
{
	public int rowOffset;

	public int intVal => Singleton<TableMgr>.Instance.GetInt(valueVStr);

	public float floatVal => Singleton<TableMgr>.Instance.GetFloat(valueVStr);

	public string stringVal => value;

	public Vector2 vector2Val => Singleton<TableMgr>.Instance.GetVec2(valueVStr);

	public Vector3 vector3Val => Singleton<TableMgr>.Instance.GetVec3(valueVStr);

	public bool boolVal => Singleton<TableMgr>.Instance.GetBool(valueVStr);

	public IReadOnlyList<int> listVal => Singleton<TableMgr>.Instance.GetListInt(valueVStr);

	public string title => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString titleVStr => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 1);

	public string value => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 2).value;

	public VString valueVStr => TDBaseTable<TDGameClientTable, TDGameClient, VString>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDGameClient left, TDGameClient right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameClient left, TDGameClient right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameClient? left, TDGameClient? right)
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

	public static bool operator !=(TDGameClient? left, TDGameClient? right)
	{
		return !(left == right);
	}
}
