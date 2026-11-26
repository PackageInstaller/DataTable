using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapBuildType
{
	[ProtoEnum(Name = "WMBT_HOUSE")]
	WmbtHouse = 1,
	[ProtoEnum(Name = "WMBT_PRODUCT")]
	WmbtProduct = 2,
	[ProtoEnum(Name = "WMBT_DECORATE")]
	WmbtDecorate = 3,
	[ProtoEnum(Name = "WMBT_CANTEEN")]
	WmbtCanteen = 4,
	[ProtoEnum(Name = "WMBT_DORM")]
	WmbtDorm = 5,
	[ProtoEnum(Name = "WMBT_PET_CANTEEN")]
	WmbtPetCanteen = 6,
	[ProtoEnum(Name = "WMBT_PRO_BUILD")]
	WmbtProBuild = 7,
	[ProtoEnum(Name = "WMBT_PRO_ORNAMENT")]
	WmbtProOrnament = 8,
	[ProtoEnum(Name = "WMBT_PRO_COMMON")]
	WmbtProCommon = 9,
	[ProtoEnum(Name = "WMBT_COOK")]
	WmbtCook = 10,
	[ProtoEnum(Name = "WMBT_HATCH")]
	WmbtHatch = 12,
	[ProtoEnum(Name = "WMBT_MANAGE")]
	WmbtManage = 13,
	[ProtoEnum(Name = "WMBT_STOREHOUSE")]
	WmbtStorehouse = 14,
	[ProtoEnum(Name = "WMBT_FIELD_NEW")]
	WmbtFieldNew = 15,
	[ProtoEnum(Name = "WMBT_FIELD_HOUSE")]
	WmbtFieldHouse = 16,
	[ProtoEnum(Name = "WMBT_PARTICLE_STORE")]
	WmbtParticleStore = 17,
	[ProtoEnum(Name = "WMBT_HOME_ORDER")]
	WmbtHomeOrder = 18,
	[ProtoEnum(Name = "WMBT_FIELD_NEW2")]
	WmbtFieldNew2 = 19,
	[ProtoEnum(Name = "WMBT_WAR_GOD_TOWER")]
	WmbtWarGodTower = 23,
	[ProtoEnum(Name = "WMBT_HOME_COLLECT")]
	WmbtHomeCollect = 24,
	[ProtoEnum(Name = "WMBT_RANCH")]
	WmbtRanch = 53,
	[ProtoEnum(Name = "WMBT_FIELD")]
	WmbtField = 54,
	[ProtoEnum(Name = "WMBT_WILD_COLLECT")]
	WmbtWildCollect = 55,
	[ProtoEnum(Name = "WMBT_ACHIEVEMENT_SHOW")]
	WmbtAchievementShow = 61,
	[ProtoEnum(Name = "WMBT_ACTIVITY_SHOW")]
	WmbtActivityShow = 62,
	[ProtoEnum(Name = "WMBT_WORLD_GAMEPLAY")]
	WmbtWorldGameplay = 63,
	[ProtoEnum(Name = "WMBT_BATCH_HATCH")]
	WmbtBatchHatch = 64,
	[ProtoEnum(Name = "WMBT_TOTEM")]
	WmbtTotem = 65,
	[ProtoEnum(Name = "WMBT_PET_SHOW")]
	WmbtPetShow = 66
}
