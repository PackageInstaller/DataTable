using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OperationalRedmarkType
{
	[OriginalName("OperationalRedmarkType_New")]
	OperationalRedmarkType_New,
	[OriginalName("OperationalRedmarkType_Mission")]
	OperationalRedmarkType_Mission,
	[OriginalName("OperationalRedmarkType_NotComplete")]
	OperationalRedmarkType_NotComplete,
	[OriginalName("OperationalRedmarkType_Daily")]
	OperationalRedmarkType_Daily,
	[OriginalName("OperationalRedmarkType_NoRedmark")]
	OperationalRedmarkType_NoRedmark,
	[OriginalName("OperationalRedmarkType_Week")]
	OperationalRedmarkType_Week
}
