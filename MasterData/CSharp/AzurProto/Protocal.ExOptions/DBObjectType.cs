using ProtoBuf;

namespace Protocal.ExOptions;

[ProtoContract]
public enum DBObjectType
{
	[ProtoEnum(Name = "DB_OBJECT_PLAYER")]
	DbObjectPlayer = 0,
	[ProtoEnum(Name = "DB_OBJECT_SCENE")]
	DbObjectScene = 1,
	[ProtoEnum(Name = "DB_GLOBAL_MAIL")]
	DbGlobalMail = 2,
	[ProtoEnum(Name = "DB_DIRTY_WORDS")]
	DbDirtyWords = 3,
	[ProtoEnum(Name = "DB_SYSTEM_INFO")]
	DbSystemInfo = 4,
	[ProtoEnum(Name = "DB_PLAYER_OFFLINE_MSG")]
	DbPlayerOfflineMsg = 6
}
