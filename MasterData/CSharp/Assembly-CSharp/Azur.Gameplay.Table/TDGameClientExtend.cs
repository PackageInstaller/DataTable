using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDGameClientExtend
{
	public static bool IsEmpty(this TDGameClient td)
	{
		return string.IsNullOrEmpty(td.value);
	}

	public static int intVal(this TDGameClient td)
	{
		return td.value.ToInt();
	}

	public static bool boolVal(this TDGameClient td)
	{
		return td.value.ToBool();
	}

	public static float floatVal(this TDGameClient td)
	{
		return td.value.ToFloat();
	}

	public static string stringVal(this TDGameClient td)
	{
		return td.value;
	}

	public static Vector2 vector2Val(this TDGameClient td)
	{
		return td.value.ToVec2();
	}

	public static Vector3 vector3Val(this TDGameClient td)
	{
		return td.value.ToVec3();
	}

	public static IReadOnlyList<IReadOnlyList<int>> listListVal(this TDGameClient td)
	{
		return Singleton<TableMgr>.Instance.GetListListInt(td.value.ToVString());
	}

	public static IReadOnlyList<int> listVal(this TDGameClient td)
	{
		return Singleton<TableMgr>.Instance.GetListInt(td.value.ToVString());
	}

	public static IReadOnlyList<string> stringListVal(this TDGameClient td)
	{
		return Singleton<TableMgr>.Instance.GetListStr(td.value.ToVString());
	}

	public static IReadOnlyList<float> floatListVal(this TDGameClient td)
	{
		return Singleton<TableMgr>.Instance.GetListFloat(td.value.ToVString());
	}
}
