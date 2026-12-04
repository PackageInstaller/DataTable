using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class UI3dCommonConfig : BeanBase
{
	public readonly int ID;

	public readonly string PrefabPath;

	public readonly int BindType;

	public readonly float[] Position;

	public readonly float[] Rotation;

	public const int __ID__ = -924144779;

	public UI3dCommonConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		PrefabPath = _buf.ReadString();
		BindType = _buf.ReadInt();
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
	}

	public static UI3dCommonConfig DeserializeUI3dCommonConfig(ByteBuf _buf)
	{
		return new UI3dCommonConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -924144779;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",PrefabPath:" + PrefabPath + ",BindType:" + BindType + ",Position:" + StringUtil.CollectionToString(Position) + ",Rotation:" + StringUtil.CollectionToString(Rotation) + ",}";
	}
}
