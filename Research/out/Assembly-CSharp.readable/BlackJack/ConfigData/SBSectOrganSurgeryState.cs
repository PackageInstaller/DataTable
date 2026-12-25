using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SBSectOrganSurgeryState
{
	[OriginalName("SBSectOrganSurgeryState_None")]
	SBSectOrganSurgeryState_None,
	[OriginalName("SBSectOrganSurgeryState_Hide")]
	SBSectOrganSurgeryState_Hide,
	[OriginalName("SBSectOrganSurgeryState_Confidential")]
	SBSectOrganSurgeryState_Confidential,
	[OriginalName("SBSectOrganSurgeryState_Lock")]
	SBSectOrganSurgeryState_Lock,
	[OriginalName("SBSectOrganSurgeryState_Unlock")]
	SBSectOrganSurgeryState_Unlock,
	[OriginalName("SBSectOrganSurgeryState_Grasp")]
	SBSectOrganSurgeryState_Grasp
}
