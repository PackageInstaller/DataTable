using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class SceneVideo : BeanBase
{
	public readonly int Id;

	public readonly string Video;

	public readonly string TexturePath;

	public readonly float Uoffset;

	public readonly List<float> Brightness;

	public readonly int AspectRatio;

	public readonly bool AutoRelease;

	public readonly int SceneType;

	public const int __ID__ = -17904270;

	public SceneVideo(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Video = _buf.ReadString();
		TexturePath = _buf.ReadString();
		Uoffset = _buf.ReadFloat();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Brightness = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			Brightness.Add(item);
		}
		AspectRatio = _buf.ReadInt();
		AutoRelease = _buf.ReadBool();
		SceneType = _buf.ReadInt();
	}

	public static SceneVideo DeserializeSceneVideo(ByteBuf _buf)
	{
		return new SceneVideo(_buf);
	}

	public override int GetTypeId()
	{
		return -17904270;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",video:" + Video + ",texturePath:" + TexturePath + ",Uoffset:" + Uoffset + ",Brightness:" + StringUtil.CollectionToString(Brightness) + ",AspectRatio:" + AspectRatio + ",AutoRelease:" + AutoRelease + ",sceneType:" + SceneType + ",}";
	}
}
