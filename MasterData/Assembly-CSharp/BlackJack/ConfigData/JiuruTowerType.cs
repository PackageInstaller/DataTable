using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum JiuruTowerType
{
	[OriginalName("JiuruTowerType_Unknow")]
	JiuruTowerType_Unknow = 0,
	[OriginalName("JiuruTowerType_Main")]
	JiuruTowerType_Main = 1,
	[OriginalName("JiuruTowerType_Fire")]
	JiuruTowerType_Fire = 101,
	[OriginalName("JiuruTowerType_Ice")]
	JiuruTowerType_Ice = 102,
	[OriginalName("JiuruTowerType_Electricity")]
	JiuruTowerType_Electricity = 103,
	[OriginalName("JiuruTowerType_Light")]
	JiuruTowerType_Light = 104,
	[OriginalName("JiuruTowerType_Shadow")]
	JiuruTowerType_Shadow = 105
}
