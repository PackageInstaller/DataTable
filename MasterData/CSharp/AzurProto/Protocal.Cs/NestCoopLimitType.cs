using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopLimitType
{
	[ProtoEnum(Name = "NCLT_ALL")]
	NcltAll,
	[ProtoEnum(Name = "NCLT_CURRENCY")]
	NcltCurrency,
	[ProtoEnum(Name = "NCLT_CATCH")]
	NcltCatch,
	[ProtoEnum(Name = "NCLT_SPECIAL")]
	NcltSpecial
}
