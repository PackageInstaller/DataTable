using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "ENUM_ROGUELIKE_REWARD_SELECT_FLAG")]
public enum EnumRoguelikeRewardSelectFlag
{
	[ProtoEnum(Name = "eROGLK_RSF_NORMAL")]
	eROGLKRSFNORMAL = 0,
	[ProtoEnum(Name = "eROGLK_RSF_SELECT")]
	eROGLKRSFSELECT = 1,
	[ProtoEnum(Name = "eROGLK_RSF_REFRESH")]
	eROGLKRSFREFRESH = 10
}
