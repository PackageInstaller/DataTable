using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RogueDungeonState
{
	[ProtoEnum(Name = "RDS_NONE")]
	RdsNone,
	[ProtoEnum(Name = "RDS_BEFORE")]
	RdsBefore,
	[ProtoEnum(Name = "RDS_CHOSENB")]
	RdsChosenb,
	[ProtoEnum(Name = "RDS_AFTER")]
	RdsAfter,
	[ProtoEnum(Name = "RDS_CHOSENA")]
	RdsChosena
}
