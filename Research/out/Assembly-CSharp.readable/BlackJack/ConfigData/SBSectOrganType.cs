using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SBSectOrganType
{
	[OriginalName("SBSectOrganType_None")]
	SBSectOrganType_None,
	[OriginalName("SBSectOrganType_Organ")]
	SBSectOrganType_Organ,
	[OriginalName("SBSectOrganType_Trap")]
	SBSectOrganType_Trap,
	[OriginalName("SBSectOrganType_JuMa")]
	SBSectOrganType_JuMa,
	[OriginalName("SBSectOrganType_Flag")]
	SBSectOrganType_Flag
}
