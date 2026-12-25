using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CampMusicType
{
	[OriginalName("CampMusicType_Unknow")]
	CampMusicType_Unknow,
	[OriginalName("CampMusicType_URLBoxMusic")]
	CampMusicType_URLBoxMusic,
	[OriginalName("CampMusicType_HomeBGM")]
	CampMusicType_HomeBGM,
	[OriginalName("CampMusicType_JiuZhouZhiYi")]
	CampMusicType_JiuZhouZhiYi,
	[OriginalName("CampMusicType_TianDiJi")]
	CampMusicType_TianDiJi
}
