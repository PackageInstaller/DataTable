using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDMallGameExtend
{
	public static bool IsEmpty(this TDMallGame td)
	{
		return string.IsNullOrEmpty(td.value);
	}

	public static int intVal(this TDMallGame td)
	{
		return td.value.ToInt();
	}

	public static bool boolVal(this TDMallGame td)
	{
		return td.value.ToBool();
	}

	public static float floatVal(this TDMallGame td)
	{
		return td.value.ToFloat();
	}

	public static string stringVal(this TDMallGame td)
	{
		return td.value;
	}

	public static Vector2 vector2Val(this TDMallGame td)
	{
		return td.value.ToVec2();
	}

	public static Vector3 vector3Val(this TDMallGame td)
	{
		return td.value.ToVec3();
	}

	public static IReadOnlyList<IReadOnlyList<int>> listListVal(this TDMallGame td)
	{
		return Singleton<TableMgr>.Instance.GetListListInt(td.valueVStr);
	}

	public static IReadOnlyList<int> listVal(this TDMallGame td)
	{
		return Singleton<TableMgr>.Instance.GetListInt(td.valueVStr);
	}

	public static IReadOnlyList<string> stringListVal(this TDMallGame td)
	{
		return Singleton<TableMgr>.Instance.GetListStr(td.valueVStr);
	}

	public static IReadOnlyList<float> floatListVal(this TDMallGame td)
	{
		return Singleton<TableMgr>.Instance.GetListFloat(td.valueVStr);
	}
}
