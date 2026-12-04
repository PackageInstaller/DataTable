using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AugmentedRealityViewDescribeBuild : BeanBase
{
	public readonly long BuildId;

	public readonly int? Title;

	public readonly List<int> Icon;

	public const int __ID__ = 1979131;

	public AugmentedRealityViewDescribeBuild(ByteBuf _buf)
	{
		BuildId = _buf.ReadLong();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Icon = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Icon.Add(item);
		}
	}

	public static AugmentedRealityViewDescribeBuild DeserializeAugmentedRealityViewDescribeBuild(ByteBuf _buf)
	{
		return new AugmentedRealityViewDescribeBuild(_buf);
	}

	public override int GetTypeId()
	{
		return 1979131;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ buildId:" + BuildId + ",title:" + Title + ",icon:" + StringUtil.CollectionToString(Icon) + ",}";
	}
}
