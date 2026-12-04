using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class ResourceBar : BeanBase
{
	public readonly int Id;

	public readonly string Name;

	public readonly string BarName;

	public readonly string BarPath;

	public readonly List<List<int>> ResourceShow;

	public const int __ID__ = 873404258;

	public ResourceBar(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		BarName = _buf.ReadString();
		BarPath = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ResourceShow = new List<List<int>>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				int item = _buf.ReadInt();
				list.Add(item);
			}
			ResourceShow.Add(list);
		}
	}

	public static ResourceBar DeserializeResourceBar(ByteBuf _buf)
	{
		return new ResourceBar(_buf);
	}

	public override int GetTypeId()
	{
		return 873404258;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",barName:" + BarName + ",barPath:" + BarPath + ",resourceShow:" + StringUtil.CollectionToString(ResourceShow) + ",}";
	}
}
