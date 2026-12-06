using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GF.DarKov.ECS;

[Serializable]
[StructLayout(LayoutKind.Explicit)]
public struct UnionValue
{
	[FieldOffset(0)]
	private UnionType type;

	[FieldOffset(4)]
	private float floatValue;

	[FieldOffset(4)]
	private bool boolValue;

	[FieldOffset(4)]
	private uint uintValue;

	[FieldOffset(4)]
	private int intValue;

	public UnionType ValueType => type;

	[SpecialName]
	public static uint MEKONCAOKFG(UnionValue IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.type)
		{
		case UnionType.Float:
			return (uint)IMBDBDFDNLH.floatValue;
		case UnionType.Uint:
			return IMBDBDFDNLH.uintValue;
		case UnionType.Int:
			return (uint)IMBDBDFDNLH.intValue;
		default:
			Debug.LogError($"{IMBDBDFDNLH.type} not implicit uint");
			return 0u;
		}
	}

	public override string ToString()
	{
		return type switch
		{
			UnionType.Float => floatValue.ToString(), 
			UnionType.Uint => uintValue.ToString(), 
			UnionType.Int => intValue.ToString(), 
			UnionType.Bool => boolValue.ToString(), 
			_ => "NULL", 
		};
	}

	[SpecialName]
	public static float MEKONCAOKFG(UnionValue IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.type)
		{
		case UnionType.Float:
			return IMBDBDFDNLH.floatValue;
		case UnionType.Uint:
			return IMBDBDFDNLH.uintValue;
		case UnionType.Int:
			return IMBDBDFDNLH.intValue;
		default:
			Debug.LogError($"{IMBDBDFDNLH.type} not implicit float");
			return 0f;
		}
	}

	[SpecialName]
	public static UnionValue MEKONCAOKFG(float IMBDBDFDNLH)
	{
		return new UnionValue
		{
			type = UnionType.Float,
			floatValue = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static UnionValue MEKONCAOKFG(int IMBDBDFDNLH)
	{
		return new UnionValue
		{
			type = UnionType.Int,
			intValue = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static int MEKONCAOKFG(UnionValue IMBDBDFDNLH)
	{
		switch (IMBDBDFDNLH.type)
		{
		case UnionType.Float:
			return (int)IMBDBDFDNLH.floatValue;
		case UnionType.Uint:
			return (int)IMBDBDFDNLH.uintValue;
		case UnionType.Int:
			return IMBDBDFDNLH.intValue;
		default:
			Debug.LogError($"{IMBDBDFDNLH.type} not implicit int");
			return 0;
		}
	}

	[SpecialName]
	public static UnionValue MEKONCAOKFG(bool IMBDBDFDNLH)
	{
		return new UnionValue
		{
			type = UnionType.Bool,
			boolValue = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static UnionValue MEKONCAOKFG(uint IMBDBDFDNLH)
	{
		return new UnionValue
		{
			type = UnionType.Uint,
			uintValue = IMBDBDFDNLH
		};
	}

	[SpecialName]
	public static bool MEKONCAOKFG(UnionValue IMBDBDFDNLH)
	{
		UnionType unionType = IMBDBDFDNLH.type;
		if (unionType == UnionType.Bool)
		{
			return IMBDBDFDNLH.boolValue;
		}
		Debug.LogError($"{IMBDBDFDNLH.type} not implicit bool");
		return false;
	}
}
