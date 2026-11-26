using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapDefine
{
	[ProtoEnum(Name = "WM_UPDATE_INTERVAL")]
	WmUpdateInterval = 1,
	[ProtoEnum(Name = "WM_SAVE_INTERVAL")]
	WmSaveInterval = 5000,
	[ProtoEnum(Name = "WM_PLAYER_EXPIRE_TIME")]
	WmPlayerExpireTime = 300,
	[ProtoEnum(Name = "WM_EXPIRE_TIME")]
	WmExpireTime = 360000,
	[ProtoEnum(Name = "WM_MAX_PLAYER_NUM")]
	WmMaxPlayerNum = 4,
	[ProtoEnum(Name = "WM_MAX_CMD_NUM")]
	WmMaxCmdNum = 256
}
