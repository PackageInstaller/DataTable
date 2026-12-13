using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SBSectShiTuType
{
	[OriginalName("SBSectShiTuType_Unknow")]
	SBSectShiTuType_Unknow,
	[OriginalName("SBSectShiTuType_Chief")]
	SBSectShiTuType_Chief,
	[OriginalName("SBSectShiTuType_Elder")]
	SBSectShiTuType_Elder,
	[OriginalName("SBSectShiTuType_FirstDisciple")]
	SBSectShiTuType_FirstDisciple,
	[OriginalName("SBSectShiTuType_SecondDisciple")]
	SBSectShiTuType_SecondDisciple
}
