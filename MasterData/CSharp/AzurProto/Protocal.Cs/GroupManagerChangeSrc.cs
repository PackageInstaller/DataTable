using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GroupManagerChangeSrc
{
	[ProtoEnum(Name = "GMS_DEAULFT")]
	GmsDeaulft,
	[ProtoEnum(Name = "GMS_SWITCH")]
	GmsSwitch
}
