using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetState
{
	[ProtoEnum(Name = "PET_NORMAL")]
	PetNormal = 0,
	[ProtoEnum(Name = "PET_HERO")]
	PetHero = 2,
	[ProtoEnum(Name = "PET_ROULETTE")]
	PetRoulette = 3,
	[ProtoEnum(Name = "PET_RIDE")]
	PetRide = 4,
	[ProtoEnum(Name = "PET_WORKING")]
	PetWorking = 5,
	[ProtoEnum(Name = "PET_RESTING")]
	PetResting = 6,
	[ProtoEnum(Name = "PET_PUZZLE_ROULETTE")]
	PetPuzzleRoulette = 7,
	[ProtoEnum(Name = "PET_HUB")]
	PetHub = 8
}
