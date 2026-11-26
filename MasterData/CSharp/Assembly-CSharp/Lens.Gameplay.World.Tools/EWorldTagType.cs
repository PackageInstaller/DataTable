namespace Lens.Gameplay.World.Tools;

public enum EWorldTagType
{
	[WorldTag("borthPos", "red", "出生点")]
	BorthPos = 0,
	[WorldTag("transferPos", "blue", "传送点")]
	TransferPos = 1,
	[WorldTag("areaBlockPos", "orange", "地图小区域块位点")]
	areaBlockPos = 2,
	[WorldTag("borthRandomPos", "orange", "从随机库拉出的出生点")]
	BorthRandomPos = 3,
	[WorldTag("standPos", "yellow", "站位")]
	StandPos = 4,
	[WorldTag("checkPos", "green", "检查点")]
	CheckPos = 5,
	[WorldTag("supportPos", "black", "辅助点（不导出）")]
	SupportPos = 6,
	[WorldTag("homePetPlant", "#82e6a0", "家园-种植宠物出生点")]
	HomePetPlant = 11,
	[WorldTag("homePetWater", "#82e6a0", "家园-浇水宠物出生点")]
	HomePetWater = 12,
	[WorldTag("homePetHarvest", "#82e6a0", "家园-收货宠物出生点")]
	HomePetHarvest = 13,
	[WorldTag("homeBoxPosition", "#82e6a0", "家园-耕作小屋位置")]
	HomeBoxPosition = 14
}
