using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BuffOperator
{
	[ProtoEnum(Name = "BuffOpe_Add")]
	BuffOpeAdd = 1,
	[ProtoEnum(Name = "BuffOpe_Del")]
	BuffOpeDel,
	[ProtoEnum(Name = "BuffOpe_Chg")]
	BuffOpeChg,
	[ProtoEnum(Name = "BuffOpe_RND")]
	BuffOpeRND,
	[ProtoEnum(Name = "BuffOpe_LOG")]
	BuffOpeLOG,
	[ProtoEnum(Name = "BuffOpe_CleanData")]
	BuffOpeCleanData,
	[ProtoEnum(Name = "BuffOpe_Combine")]
	BuffOpeCombine,
	[ProtoEnum(Name = "BuffOpe_DotDoExecute")]
	BuffOpeDotDoExecute,
	[ProtoEnum(Name = "BuffOpe_DotDoEnd")]
	BuffOpeDotDoEnd,
	[ProtoEnum(Name = "BuffOpe_RemoteAdd")]
	BuffOpeRemoteAdd,
	[ProtoEnum(Name = "BuffOpe_BornElement")]
	BuffOpeBornElement,
	[ProtoEnum(Name = "BuffOpe_RemoteDel")]
	BuffOpeRemoteDel
}
