using Luban.Serialization;

namespace cfg.client;

public sealed class GuideMap : BeanBase
{
	public readonly int MapId;

	public readonly bool IngameGuide;

	public readonly bool IngameOnlyOnce;

	public readonly bool SettlementGuid;

	public readonly int SettlementGuidId;

	public readonly bool OnlyWin;

	public readonly bool SettlementOnlyOnce;

	public const int __ID__ = -341788765;

	public GuideMap(ByteBuf _buf)
	{
		MapId = _buf.ReadInt();
		IngameGuide = _buf.ReadBool();
		IngameOnlyOnce = _buf.ReadBool();
		SettlementGuid = _buf.ReadBool();
		SettlementGuidId = _buf.ReadInt();
		OnlyWin = _buf.ReadBool();
		SettlementOnlyOnce = _buf.ReadBool();
	}

	public static GuideMap DeserializeGuideMap(ByteBuf _buf)
	{
		return new GuideMap(_buf);
	}

	public override int GetTypeId()
	{
		return -341788765;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ mapId:" + MapId + ",ingameGuide:" + IngameGuide + ",ingameOnlyOnce:" + IngameOnlyOnce + ",settlementGuid:" + SettlementGuid + ",settlementGuidId:" + SettlementGuidId + ",onlyWin:" + OnlyWin + ",settlementOnlyOnce:" + SettlementOnlyOnce + ",}";
	}
}
