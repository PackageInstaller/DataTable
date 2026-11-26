using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GrowUpShopGoodStateType
{
	[ProtoEnum(Name = "GROWUP_SHOP_GOOD_STATE_INVALID")]
	GrowupShopGoodStateInvalid,
	[ProtoEnum(Name = "GROWUP_SHOP_GOOD_STATE_NORMAL")]
	GrowupShopGoodStateNormal,
	[ProtoEnum(Name = "GROWUP_SHOP_GOOD_STATE_SELL_OUT")]
	GrowupShopGoodStateSellOut,
	[ProtoEnum(Name = "GROWUP_SHOP_GOOD_STATE_OUT_DAY")]
	GrowupShopGoodStateOutDay
}
