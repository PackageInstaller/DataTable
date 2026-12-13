using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActorGender
{
	[OriginalName("ActorGender_unknow")]
	ActorGender_unknow,
	[OriginalName("ActorGender_male")]
	ActorGender_male,
	[OriginalName("ActorGender_female")]
	ActorGender_female
}
