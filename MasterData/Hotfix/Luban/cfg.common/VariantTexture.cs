using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class VariantTexture : BeanBase
{
	public readonly string SubareaId;

	public readonly List<int> TextureList;

	public readonly List<int> Weight;

	public const int __ID__ = -1027083431;

	public VariantTexture(ByteBuf _buf)
	{
		SubareaId = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TextureList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			TextureList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weight = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Weight.Add(item2);
		}
	}

	public static VariantTexture DeserializeVariantTexture(ByteBuf _buf)
	{
		return new VariantTexture(_buf);
	}

	public override int GetTypeId()
	{
		return -1027083431;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ SubareaId:" + SubareaId + ",TextureList:" + StringUtil.CollectionToString(TextureList) + ",weight:" + StringUtil.CollectionToString(Weight) + ",}";
	}
}
