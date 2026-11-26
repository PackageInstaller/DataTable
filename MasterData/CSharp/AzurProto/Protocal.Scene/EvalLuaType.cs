using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public enum EvalLuaType
{
	[ProtoEnum(Name = "ELT_Scene_Init")]
	ELTSceneInit = 1,
	[ProtoEnum(Name = "ELT_Scene_Quit")]
	ELTSceneQuit,
	[ProtoEnum(Name = "ELT_Scene_Query")]
	ELTSceneQuery,
	[ProtoEnum(Name = "ELT_Scene_Assign")]
	ELTSceneAssign,
	[ProtoEnum(Name = "ELT_Scene_SyncOnline")]
	ELTSceneSyncOnline
}
