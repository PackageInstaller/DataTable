using Luban.Serialization;

namespace cfg.common;

public sealed class GameRewardConfig : BeanBase
{
	public readonly int Id;

	public readonly int Exp;

	public readonly int Item;

	public const int __ID__ = 1527600678;

	public GameRewardConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Exp = _buf.ReadInt();
		Item = _buf.ReadInt();
	}

	public static GameRewardConfig DeserializeGameRewardConfig(ByteBuf _buf)
	{
		return new GameRewardConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1527600678;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",exp:" + Exp + ",item:" + Item + ",}";
	}
}
