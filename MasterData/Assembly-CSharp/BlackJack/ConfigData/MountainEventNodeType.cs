using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MountainEventNodeType
{
	[OriginalName("MountainEventNodeType_Unknow")]
	MountainEventNodeType_Unknow,
	[OriginalName("MountainEventNodeType_Shop")]
	MountainEventNodeType_Shop,
	[OriginalName("MountainEventNodeType_Lottery")]
	MountainEventNodeType_Lottery,
	[OriginalName("MountainEventNodeType_Pray")]
	MountainEventNodeType_Pray,
	[OriginalName("MountainEventNodeType_Normal")]
	MountainEventNodeType_Normal,
	[OriginalName("MountainEventNodeType_Better")]
	MountainEventNodeType_Better,
	[OriginalName("MountainEventNodeType_Best")]
	MountainEventNodeType_Best
}
