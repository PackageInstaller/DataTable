using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateEventType
{
	[OriginalName("TearlessGateEventType_Invalid")]
	TearlessGateEventType_Invalid = 0,
	[OriginalName("TearlessGateEventType_StartPoint")]
	TearlessGateEventType_StartPoint = 1,
	[OriginalName("TearlessGateEventType_Destination")]
	TearlessGateEventType_Destination = 2,
	[OriginalName("TearlessGateEventType_Drop")]
	TearlessGateEventType_Drop = 3,
	[OriginalName("TearlessGateEventType_Dialog")]
	TearlessGateEventType_Dialog = 4,
	[OriginalName("TearlessGateEventType_Shop")]
	TearlessGateEventType_Shop = 5,
	[OriginalName("TearlessGateEventType_Choose")]
	TearlessGateEventType_Choose = 6,
	[OriginalName("TearlessGateEventType_Battle")]
	TearlessGateEventType_Battle = 7,
	[OriginalName("TearlessGateEventType_Cost")]
	TearlessGateEventType_Cost = 8,
	[OriginalName("TearlessGateEventType_ReviveCharacter")]
	TearlessGateEventType_ReviveCharacter = 9,
	[OriginalName("TearlessGateEventType_ChangeFatigue")]
	TearlessGateEventType_ChangeFatigue = 10,
	[OriginalName("TearlessGateEventType_Placeholder")]
	TearlessGateEventType_Placeholder = 11,
	[OriginalName("TearlessGateEventType_KillMonster")]
	TearlessGateEventType_KillMonster = 12,
	[OriginalName("TearlessGateEventType_EnterHiddenLevel")]
	TearlessGateEventType_EnterHiddenLevel = 13,
	[OriginalName("TearlessGateEventType_ExitHiddenLevel")]
	TearlessGateEventType_ExitHiddenLevel = 14,
	[OriginalName("TearlessGateEventType_ChangeFabaoEnergy")]
	TearlessGateEventType_ChangeFabaoEnergy = 15,
	[OriginalName("TearlessGateEventType_ChangeItemRarity")]
	TearlessGateEventType_ChangeItemRarity = 16,
	[OriginalName("TearlessGateEventType_AttachBuf")]
	TearlessGateEventType_AttachBuf = 17,
	[OriginalName("TearlessGateEventType_Chain")]
	TearlessGateEventType_Chain = 100,
	[OriginalName("TearlessGateEventType_RevealGrid")]
	TearlessGateEventType_RevealGrid = 101,
	[OriginalName("TearlessGateEventType_PerfectExploration")]
	TearlessGateEventType_PerfectExploration = 102,
	[OriginalName("TearlessGateEventType_PlaceEvent")]
	TearlessGateEventType_PlaceEvent = 103,
	[OriginalName("TearlessGateEventType_Block")]
	TearlessGateEventType_Block = 200
}
