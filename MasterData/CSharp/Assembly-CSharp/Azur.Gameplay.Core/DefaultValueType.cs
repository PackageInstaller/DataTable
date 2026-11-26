using System.Runtime.InteropServices;
using UnityEngine;

namespace Azur.Gameplay.Core;

[StructLayout(LayoutKind.Explicit, Size = 1)]
internal struct DefaultValueType
{
	[FieldOffset(0)]
	public bool ValueBool;

	[FieldOffset(0)]
	public int ValueInt32;

	[FieldOffset(0)]
	public uint ValueUint32;

	[FieldOffset(0)]
	public long ValueInt64;

	[FieldOffset(0)]
	public ulong ValueUlong;

	[FieldOffset(0)]
	public float ValueFloat;

	[FieldOffset(0)]
	public double ValueDouble;

	[FieldOffset(0)]
	public Vector2 ValueV2;

	[FieldOffset(0)]
	public Vector3 ValueV3;

	[FieldOffset(0)]
	public Quaternion Quatrenion;

	[FieldOffset(0)]
	public ulong ValueUInt64;
}
