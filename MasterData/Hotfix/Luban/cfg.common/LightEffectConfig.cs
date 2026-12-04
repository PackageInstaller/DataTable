using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LightEffectConfig : BeanBase
{
	public readonly int Id;

	public readonly float[] LightRotation;

	public readonly int[] LightColor;

	public readonly int[] LowLightColor;

	public readonly float LightIntensity;

	public readonly int LightRenderMode;

	public readonly List<int> LightCullingMask;

	public readonly int LightShadowType;

	public readonly float[] LightPosition;

	public readonly float LightRange;

	public const int __ID__ = -1340664058;

	public LightEffectConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LightRotation = new float[num];
		for (int i = 0; i < num; i++)
		{
			float num2 = _buf.ReadFloat();
			LightRotation[i] = num2;
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		LightColor = new int[num3];
		for (int j = 0; j < num3; j++)
		{
			int num4 = _buf.ReadInt();
			LightColor[j] = num4;
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		LowLightColor = new int[num5];
		for (int k = 0; k < num5; k++)
		{
			int num6 = _buf.ReadInt();
			LowLightColor[k] = num6;
		}
		LightIntensity = _buf.ReadFloat();
		LightRenderMode = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		LightCullingMask = new List<int>(num7);
		for (int l = 0; l < num7; l++)
		{
			int item = _buf.ReadInt();
			LightCullingMask.Add(item);
		}
		LightShadowType = _buf.ReadInt();
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		LightPosition = new float[num8];
		for (int m = 0; m < num8; m++)
		{
			float num9 = _buf.ReadFloat();
			LightPosition[m] = num9;
		}
		LightRange = _buf.ReadFloat();
	}

	public static LightEffectConfig DeserializeLightEffectConfig(ByteBuf _buf)
	{
		return new LightEffectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1340664058;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",LightRotation:" + StringUtil.CollectionToString(LightRotation) + ",LightColor:" + StringUtil.CollectionToString(LightColor) + ",LowLightColor:" + StringUtil.CollectionToString(LowLightColor) + ",LightIntensity:" + LightIntensity + ",LightRenderMode:" + LightRenderMode + ",LightCullingMask:" + StringUtil.CollectionToString(LightCullingMask) + ",LightShadowType:" + LightShadowType + ",LightPosition:" + StringUtil.CollectionToString(LightPosition) + ",LightRange:" + LightRange + ",}";
	}
}
