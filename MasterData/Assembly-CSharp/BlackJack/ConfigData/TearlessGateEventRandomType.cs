using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateEventRandomType
{
	[OriginalName("TearlessGateEventRandomType_Invalid")]
	TearlessGateEventRandomType_Invalid,
	[OriginalName("TearlessGateEventRandomType_Single")]
	TearlessGateEventRandomType_Single,
	[OriginalName("TearlessGateEventRandomType_Group")]
	TearlessGateEventRandomType_Group
}
