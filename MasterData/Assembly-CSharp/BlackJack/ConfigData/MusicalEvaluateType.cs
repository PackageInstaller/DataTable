using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MusicalEvaluateType
{
	[OriginalName("MusicalEvaluateType_Miss")]
	MusicalEvaluateType_Miss,
	[OriginalName("MusicalEvaluateType_Good")]
	MusicalEvaluateType_Good,
	[OriginalName("MusicalEvaluateType_Perfect")]
	MusicalEvaluateType_Perfect,
	[OriginalName("MusicalEvaluateType_Excellent")]
	MusicalEvaluateType_Excellent
}
