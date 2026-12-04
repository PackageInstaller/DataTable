using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum PERFORMANCE_HISTORY
{
	[OriginalName("KILL")]
	Kill,
	[OriginalName("DEAD")]
	Dead,
	[OriginalName("ASSIST")]
	Assist,
	[OriginalName("GOLD")]
	Gold,
	[OriginalName("GRADE")]
	Grade,
	[OriginalName("ORG_DAN")]
	OrgDan,
	[OriginalName("CUR_DAN")]
	CurDan,
	[OriginalName("ORG_SCORE")]
	OrgScore,
	[OriginalName("CUR_SCORE")]
	CurScore,
	[OriginalName("PUSH_DISTANCE")]
	PushDistance,
	[OriginalName("DAN_PROTECTED")]
	DanProtected
}
