using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AvatarDecorationLocation : BeanBase
{
	public readonly int Id;

	public readonly float[] Position;

	public readonly float[] Rotation;

	public readonly float[] Scale;

	public readonly bool NeedSpringFollow;

	public readonly float[] Speed;

	public const int __ID__ = -218332031;

	public AvatarDecorationLocation(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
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
		NeedSpringFollow = _buf.ReadBool();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		Speed = new float[num7];
		for (int l = 0; l < num7; l++)
		{
			float num8 = _buf.ReadFloat();
			Speed[l] = num8;
		}
	}

	public static AvatarDecorationLocation DeserializeAvatarDecorationLocation(ByteBuf _buf)
	{
		return new AvatarDecorationLocation(_buf);
	}

	public override int GetTypeId()
	{
		return -218332031;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",position:" + StringUtil.CollectionToString(Position) + ",rotation:" + StringUtil.CollectionToString(Rotation) + ",scale:" + StringUtil.CollectionToString(Scale) + ",needSpringFollow:" + NeedSpringFollow + ",speed:" + StringUtil.CollectionToString(Speed) + ",}";
	}
}
