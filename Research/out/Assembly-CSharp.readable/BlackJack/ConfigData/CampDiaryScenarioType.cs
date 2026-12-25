using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CampDiaryScenarioType
{
	[OriginalName("CampDiaryScenarioType_Unknow")]
	CampDiaryScenarioType_Unknow,
	[OriginalName("CampDiaryScenarioType_Event")]
	CampDiaryScenarioType_Event,
	[OriginalName("CampDiaryScenarioType_CampOperation")]
	CampDiaryScenarioType_CampOperation
}
