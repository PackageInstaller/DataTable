using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class FormationCamera : BeanBase
{
	public readonly int Id;

	public readonly string Scene;

	public readonly float[] Position;

	public readonly float[] Rotation;

	public readonly float[] Scale;

	public readonly float Fov;

	public readonly int[] TransitionTime;

	public readonly int[] TransitionType;

	public const int __ID__ = 1099348243;

	public FormationCamera(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Scene = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Position = new float[num];
		for (int i = 0; i < num; i++)
		{
			float num2 = _buf.ReadFloat();
			Position[i] = num2;
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Rotation = new float[num3];
		for (int j = 0; j < num3; j++)
		{
			float num4 = _buf.ReadFloat();
			Rotation[j] = num4;
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		Scale = new float[num5];
		for (int k = 0; k < num5; k++)
		{
			float num6 = _buf.ReadFloat();
			Scale[k] = num6;
		}
		Fov = _buf.ReadFloat();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		TransitionTime = new int[num7];
		for (int l = 0; l < num7; l++)
		{
			int num8 = _buf.ReadInt();
			TransitionTime[l] = num8;
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		TransitionType = new int[num9];
		for (int m = 0; m < num9; m++)
		{
			int num10 = _buf.ReadInt();
			TransitionType[m] = num10;
		}
	}

	public static FormationCamera DeserializeFormationCamera(ByteBuf _buf)
	{
		return new FormationCamera(_buf);
	}

	public override int GetTypeId()
	{
		return 1099348243;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",scene:" + Scene + ",position:" + StringUtil.CollectionToString(Position) + ",rotation:" + StringUtil.CollectionToString(Rotation) + ",scale:" + StringUtil.CollectionToString(Scale) + ",fov:" + Fov + ",TransitionTime:" + StringUtil.CollectionToString(TransitionTime) + ",TransitionType:" + StringUtil.CollectionToString(TransitionType) + ",}";
	}
}
