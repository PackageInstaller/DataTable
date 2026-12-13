using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OperationalActivityActivitionType
{
	[OriginalName("OperationalActivityActivitionType_None")]
	OperationalActivityActivitionType_None,
	[OriginalName("OperationalActivityActivitionType_ServerOpen")]
	OperationalActivityActivitionType_ServerOpen,
	[OriginalName("OperationalActivityActivitionType_PlayerCreated")]
	OperationalActivityActivitionType_PlayerCreated,
	[OriginalName("OperationalActivityActivitionType_ActiveForever")]
	OperationalActivityActivitionType_ActiveForever
}
