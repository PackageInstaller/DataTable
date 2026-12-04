using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
[StructLayout(LayoutKind.Explicit, Size = 144)]
internal struct GpuInstanceData
{
	[FieldOffset(0)]
	public float4 ObjectToWorldC0;

	[FieldOffset(16)]
	public float4 ObjectToWorldC1;

	[FieldOffset(32)]
	public float4 ObjectToWorldC2;

	[FieldOffset(48)]
	public float4 ObjectToWorldC3;

	[FieldOffset(64)]
	public float4 WorldToObjectC0;

	[FieldOffset(80)]
	public float4 WorldToObjectC1;

	[FieldOffset(96)]
	public float4 WorldToObjectC2;

	[FieldOffset(112)]
	public float4 WorldToObjectC3;

	[FieldOffset(128)]
	public float4 SelectionData;

	public float SelectionIntensity
	{
		get
		{
			return SelectionData.x;
		}
		set
		{
			SelectionData.x = value;
		}
	}

	public float InvalidIntensity
	{
		get
		{
			return SelectionData.y;
		}
		set
		{
			SelectionData.y = value;
		}
	}
}
