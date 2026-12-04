using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AugmentedRealityViewConfig : BeanBase
{
	public readonly int ViewType;

	public readonly List<string> SimpleShowList;

	public readonly float DetectRange;

	public const int __ID__ = -1673170518;

	public AugmentedRealityViewConfig(ByteBuf _buf)
	{
		ViewType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SimpleShowList = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			SimpleShowList.Add(item);
		}
		DetectRange = _buf.ReadFloat();
	}

	public static AugmentedRealityViewConfig DeserializeAugmentedRealityViewConfig(ByteBuf _buf)
	{
		return new AugmentedRealityViewConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1673170518;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ viewType:" + ViewType + ",simpleShowList:" + StringUtil.CollectionToString(SimpleShowList) + ",detectRange:" + DetectRange + ",}";
	}
}
