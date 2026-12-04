using Luban.Serialization;

namespace cfg.common;

public sealed class MonsterAttribute : BeanBase
{
	public readonly int Id;

	public readonly float HpRate;

	public readonly float ArmorRate;

	public readonly float AttackRate;

	public const int __ID__ = -1592039003;

	public MonsterAttribute(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		HpRate = _buf.ReadFloat();
		ArmorRate = _buf.ReadFloat();
		AttackRate = _buf.ReadFloat();
	}

	public static MonsterAttribute DeserializeMonsterAttribute(ByteBuf _buf)
	{
		return new MonsterAttribute(_buf);
	}

	public override int GetTypeId()
	{
		return -1592039003;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",hpRate:" + HpRate + ",armorRate:" + ArmorRate + ",attackRate:" + AttackRate + ",}";
	}
}
