using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WorldMapType
{
	[OriginalName("WorldMapType_Unknow")]
	WorldMapType_Unknow,
	[OriginalName("WorldMapType_Normal")]
	WorldMapType_Normal,
	[OriginalName("WorldMapType_Ghostdom")]
	WorldMapType_Ghostdom,
	[OriginalName("WorldMapType_Maze")]
	WorldMapType_Maze,
	[OriginalName("WorldMapType_StrangeMaze")]
	WorldMapType_StrangeMaze,
	[OriginalName("WorldMapType_Maze2")]
	WorldMapType_Maze2,
	[OriginalName("WorldMapType_XianJian")]
	WorldMapType_XianJian,
	[OriginalName("WorldMapType_NewNormal")]
	WorldMapType_NewNormal,
	[OriginalName("WorldMapType_BaoQingTian")]
	WorldMapType_BaoQingTian,
	[OriginalName("WorldMapType_StrangeMaze2")]
	WorldMapType_StrangeMaze2
}
