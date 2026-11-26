using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum QueryObjState
{
	[ProtoEnum(Name = "QueryObjState_Invalid")]
	QueryObjStateInvalid,
	[ProtoEnum(Name = "QueryObjState_UnComplete")]
	QueryObjStateUnComplete,
	[ProtoEnum(Name = "QueryObjState_Complete")]
	QueryObjStateComplete
}
