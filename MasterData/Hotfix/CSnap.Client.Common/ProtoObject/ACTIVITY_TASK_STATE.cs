using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACTIVITY_TASK_STATE
{
	[OriginalName("ATS_Doing")]
	AtsDoing,
	[OriginalName("ATS_Complete")]
	AtsComplete,
	[OriginalName("ATS_Receive")]
	AtsReceive
}
