using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum AbyssModeType
{
	[ProtoEnum(Name = "ABYSS_MODE_NULL")]
	AbyssModeNull,
	[ProtoEnum(Name = "ABYSS_MODE_NEWER")]
	AbyssModeNewer,
	[ProtoEnum(Name = "ABYSS_MODE_PERSISTANT")]
	AbyssModePersistant,
	[ProtoEnum(Name = "ABYSS_MODE_ROTATION")]
	AbyssModeRotation
}
