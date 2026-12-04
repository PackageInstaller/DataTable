using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelAtmosphereConfig : BeanBase
{
	public readonly int ID;

	public readonly List<int> Tip;

	public readonly float FogRate;

	public readonly float LerpTime;

	public const int __ID__ = 1682059973;

	public LevelAtmosphereConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Tip = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Tip.Add(item);
		}
		FogRate = _buf.ReadFloat();
		LerpTime = _buf.ReadFloat();
	}

	public static LevelAtmosphereConfig DeserializeLevelAtmosphereConfig(ByteBuf _buf)
	{
		return new LevelAtmosphereConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1682059973;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",tip:" + StringUtil.CollectionToString(Tip) + ",fogRate:" + FogRate + ",lerpTime:" + LerpTime + ",}";
	}
}
