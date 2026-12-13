using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GDTribulationFabaoStrengthType
{
	[OriginalName("GDTribulationFabaoStrengthType_Unknow")]
	GDTribulationFabaoStrengthType_Unknow,
	[OriginalName("GDTribulationFabaoStrengthType_SKillFaBaoPoint")]
	GDTribulationFabaoStrengthType_SKillFaBaoPoint,
	[OriginalName("GDTribulationFabaoStrengthType_TurnRecover")]
	GDTribulationFabaoStrengthType_TurnRecover,
	[OriginalName("GDTribulationFabaoStrengthType_CoolDown")]
	GDTribulationFabaoStrengthType_CoolDown,
	[OriginalName("GDTribulationFabaoStrengthType_SkillBuf")]
	GDTribulationFabaoStrengthType_SkillBuf,
	[OriginalName("GDTribulationFabaoStrengthType_SlotLevel")]
	GDTribulationFabaoStrengthType_SlotLevel
}
