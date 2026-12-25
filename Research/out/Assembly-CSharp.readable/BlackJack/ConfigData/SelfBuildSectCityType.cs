using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SelfBuildSectCityType
{
	[OriginalName("SelfBuildSectCityType_Unknow")]
	SelfBuildSectCityType_Unknow,
	[OriginalName("SelfBuildSectCityType_Main")]
	SelfBuildSectCityType_Main,
	[OriginalName("SelfBuildSectCityType_Front")]
	SelfBuildSectCityType_Front,
	[OriginalName("SelfBuildSectCityType_Middle")]
	SelfBuildSectCityType_Middle,
	[OriginalName("SelfBuildSectCityType_Back")]
	SelfBuildSectCityType_Back
}
