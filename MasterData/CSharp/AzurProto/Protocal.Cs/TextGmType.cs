using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TextGmType
{
	[ProtoEnum(Name = "NICKNAME")]
	Nickname = 1,
	[ProtoEnum(Name = "SIGNATURE")]
	Signature,
	[ProtoEnum(Name = "HOME_NAME")]
	HomeName,
	[ProtoEnum(Name = "KIBO_NAME")]
	KiboName,
	[ProtoEnum(Name = "KIBO_BOX_NAME")]
	KiboBoxName,
	[ProtoEnum(Name = "DORMITORY_NAME")]
	DormitoryName,
	[ProtoEnum(Name = "GROUP_NAME")]
	GroupName,
	[ProtoEnum(Name = "FREIND_REMARK")]
	FreindRemark,
	[ProtoEnum(Name = "MAP_MARK")]
	MapMark,
	[ProtoEnum(Name = "PHOTO_TEMPLATE")]
	PhotoTemplate,
	[ProtoEnum(Name = "SCENE_TEMPLATE")]
	SceneTemplate
}
