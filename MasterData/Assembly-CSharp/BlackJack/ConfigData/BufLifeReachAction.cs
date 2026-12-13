using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BufLifeReachAction
{
	[OriginalName("BufLifeReachAction_None")]
	BufLifeReachAction_None,
	[OriginalName("BufLifeReachAction_AddBuffSelf")]
	BufLifeReachAction_AddBuffSelf,
	[OriginalName("BufLifeReachAction_Morph")]
	BufLifeReachAction_Morph
}
