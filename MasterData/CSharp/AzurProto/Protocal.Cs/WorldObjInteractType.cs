using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldObjInteractType
{
	[ProtoEnum(Name = "INTERACT_NORMAL")]
	InteractNormal,
	[ProtoEnum(Name = "INTERACT_COLLECT_TOOL")]
	InteractCollectTool,
	[ProtoEnum(Name = "INTERACT_ATTACKED")]
	InteractAttacked
}
