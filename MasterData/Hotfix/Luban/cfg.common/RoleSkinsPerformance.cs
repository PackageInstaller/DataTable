using Luban.Serialization;

namespace cfg.common;

public sealed class RoleSkinsPerformance : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly string Animation;

	public readonly int Voice;

	public readonly float CyclingCD;

	public readonly int Explain;

	public const int __ID__ = 969458835;

	public RoleSkinsPerformance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Animation = _buf.ReadString();
		Voice = _buf.ReadInt();
		CyclingCD = _buf.ReadFloat();
		Explain = _buf.ReadInt();
	}

	public static RoleSkinsPerformance DeserializeRoleSkinsPerformance(ByteBuf _buf)
	{
		return new RoleSkinsPerformance(_buf);
	}

	public override int GetTypeId()
	{
		return 969458835;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",animation:" + Animation + ",voice:" + Voice + ",CyclingCD:" + CyclingCD + ",explain:" + Explain + ",}";
	}
}
