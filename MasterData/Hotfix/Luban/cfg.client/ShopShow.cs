using Luban.Serialization;

namespace cfg.client;

public sealed class ShopShow : BeanBase
{
	public readonly int Id;

	public readonly int ProductId;

	public readonly int Icon;

	public readonly string PrefabName;

	public readonly int? Title;

	public readonly int Order;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly int NavigateID;

	public const int __ID__ = 626800118;

	public ShopShow(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ProductId = _buf.ReadInt();
		Icon = _buf.ReadInt();
		PrefabName = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		Order = _buf.ReadInt();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		NavigateID = _buf.ReadInt();
	}

	public static ShopShow DeserializeShopShow(ByteBuf _buf)
	{
		return new ShopShow(_buf);
	}

	public override int GetTypeId()
	{
		return 626800118;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",productId:" + ProductId + ",icon:" + Icon + ",prefabName:" + PrefabName + ",title:" + Title + ",order:" + Order + ",startTime:" + StartTime + ",endTime:" + EndTime + ",navigateID:" + NavigateID + ",}";
	}
}
