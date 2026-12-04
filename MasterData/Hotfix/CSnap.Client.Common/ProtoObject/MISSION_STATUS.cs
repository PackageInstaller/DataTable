using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum MISSION_STATUS
{
	[OriginalName("MS_NORMAL")]
	MsNormal,
	[OriginalName("MS_INIT")]
	MsInit,
	[OriginalName("MS_FINISHED")]
	MsFinished
}
