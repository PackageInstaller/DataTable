using Luban.Serialization;

namespace cfg.common;

public sealed class ShopDropBlack : BeanBase
{
	public readonly int Id;

	public const int __ID__ = 108266775;

	public ShopDropBlack(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static ShopDropBlack DeserializeShopDropBlack(ByteBuf _buf)
	{
		return new ShopDropBlack(_buf);
	}

	public override int GetTypeId()
	{
		return 108266775;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
