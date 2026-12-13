using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CooperateType
{
	[OriginalName("CooperateType_None")]
	CooperateType_None,
	[OriginalName("CooperateType_ChangeSign")]
	CooperateType_ChangeSign,
	[OriginalName("CooperateType_AddBuff")]
	CooperateType_AddBuff,
	[OriginalName("CooperateType_Attack")]
	CooperateType_Attack,
	[OriginalName("CooperateType_Debuff")]
	CooperateType_Debuff
}
