using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public enum REPORT_PLAYER_TYPE
{
	[OriginalName("REPORT_PLAYER_TYPE_NULL")]
	Null,
	[OriginalName("REPORT_PLAYER_TYPE_HUMAN")]
	Human,
	[OriginalName("REPORT_PLAYER_TYPE_AI")]
	Ai
}
