using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StarCrystalSlotType
{
	[OriginalName("StarCrystalSlotType_None")]
	StarCrystalSlotType_None,
	[OriginalName("StarCrystalSlotType_AttackPhysic")]
	StarCrystalSlotType_AttackPhysic,
	[OriginalName("StarCrystalSlotType_AttackMagic")]
	StarCrystalSlotType_AttackMagic,
	[OriginalName("StarCrystalSlotType_DefendPhysic")]
	StarCrystalSlotType_DefendPhysic,
	[OriginalName("StarCrystalSlotType_DefendMagic")]
	StarCrystalSlotType_DefendMagic,
	[OriginalName("StarCrystalSlotType_HpPhysic")]
	StarCrystalSlotType_HpPhysic,
	[OriginalName("StarCrystalSlotType_HpMagic")]
	StarCrystalSlotType_HpMagic
}
