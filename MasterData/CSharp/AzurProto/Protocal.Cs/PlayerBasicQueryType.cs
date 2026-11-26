using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerBasicQueryType
{
	[ProtoEnum(Name = "PBQT_ALL")]
	PbqtAll,
	[ProtoEnum(Name = "PBQT_NAME")]
	PbqtName,
	[ProtoEnum(Name = "PBQT_OFFLINE_TIME")]
	PbqtOfflineTime,
	[ProtoEnum(Name = "PBQT_FACE_MINI")]
	PbqtFaceMini,
	[ProtoEnum(Name = "PBQT_FACE_HALF")]
	PbqtFaceHalf,
	[ProtoEnum(Name = "PBQT_FACE_BATTLE")]
	PbqtFaceBattle,
	[ProtoEnum(Name = "PBQT_FACE_DIY")]
	PbqtFaceDiy,
	[ProtoEnum(Name = "PBQT_SIGN")]
	PbqtSign,
	[ProtoEnum(Name = "PBQT_PET")]
	PbqtPet,
	[ProtoEnum(Name = "PBQT_SIMPLE_SHOW")]
	PbqtSimpleShow,
	[ProtoEnum(Name = "PBQT_COMPLEX_SHOW")]
	PbqtComplexShow,
	[ProtoEnum(Name = "PBQT_LEVEL")]
	PbqtLevel,
	[ProtoEnum(Name = "PBQT_MONEY")]
	PbqtMoney,
	[ProtoEnum(Name = "PBQT_TITLE")]
	PbqtTitle,
	[ProtoEnum(Name = "PBQT_BIRTH")]
	PbqtBirth,
	[ProtoEnum(Name = "PBQT_STAND_PLATES")]
	PbqtStandPlates,
	[ProtoEnum(Name = "PBQT_APPAREL_INFO")]
	PbqtApparelInfo,
	[ProtoEnum(Name = "PBQT_SHOW_CASE")]
	PbqtShowCase
}
