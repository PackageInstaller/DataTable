using Luban.Serialization;

namespace cfg.client;

public sealed class GameStore : BeanBase
{
	public readonly int Id;

	public readonly int ItemType;

	public readonly int ItemTypeParam;

	public readonly int Args;

	public readonly int ItemPrice;

	public readonly int SalePrice;

	public readonly int BuyCD;

	public readonly int ReferenceSkill;

	public readonly int ShowItem;

	public readonly int Exp;

	public const int __ID__ = 1061210508;

	public GameStore(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ItemType = _buf.ReadInt();
		ItemTypeParam = _buf.ReadInt();
		Args = _buf.ReadInt();
		ItemPrice = _buf.ReadInt();
		SalePrice = _buf.ReadInt();
		BuyCD = _buf.ReadInt();
		ReferenceSkill = _buf.ReadInt();
		ShowItem = _buf.ReadInt();
		Exp = _buf.ReadInt();
	}

	public static GameStore DeserializeGameStore(ByteBuf _buf)
	{
		return new GameStore(_buf);
	}

	public override int GetTypeId()
	{
		return 1061210508;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ItemType:" + ItemType + ",ItemTypeParam:" + ItemTypeParam + ",args:" + Args + ",ItemPrice:" + ItemPrice + ",SalePrice:" + SalePrice + ",BuyCD:" + BuyCD + ",ReferenceSkill:" + ReferenceSkill + ",ShowItem:" + ShowItem + ",Exp:" + Exp + ",}";
	}
}
