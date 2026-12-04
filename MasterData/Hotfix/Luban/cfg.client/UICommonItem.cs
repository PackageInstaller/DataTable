using System;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class UICommonItem : BeanBase
{
	public readonly string Id;

	public readonly int[] ResourcesCommonItemParam;

	public readonly long ReturnButtonCommonItemParam;

	public const int __ID__ = 462676629;

	public UICommonItem(ByteBuf _buf)
	{
		Id = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ResourcesCommonItemParam = new int[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadInt();
			ResourcesCommonItemParam[i] = num2;
		}
		ReturnButtonCommonItemParam = _buf.ReadLong();
	}

	public static UICommonItem DeserializeUICommonItem(ByteBuf _buf)
	{
		return new UICommonItem(_buf);
	}

	public override int GetTypeId()
	{
		return 462676629;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ResourcesCommonItemParam:" + StringUtil.CollectionToString(ResourcesCommonItemParam) + ",ReturnButtonCommonItemParam:" + ReturnButtonCommonItemParam + ",}";
	}
}
