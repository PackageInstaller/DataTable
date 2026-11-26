using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HPRechargeType
{
	[ProtoEnum(Name = "HPRT_VALUE")]
	HprtValue = 1,
	[ProtoEnum(Name = "HPRT_RATE")]
	HprtRate
}
