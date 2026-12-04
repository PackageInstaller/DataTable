using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BirthContinentStatus
{
	[OriginalName("BCS_None")]
	BcsNone,
	[OriginalName("BCS_Normal")]
	BcsNormal,
	[OriginalName("BCS_Crowded")]
	BcsCrowded,
	[OriginalName("BCS_Full")]
	BcsFull
}
