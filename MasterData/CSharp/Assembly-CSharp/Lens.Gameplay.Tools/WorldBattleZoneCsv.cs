namespace Lens.Gameplay.Tools;

[CsvTable("world_battle_zone", CsvType.Designer)]
public class WorldBattleZoneCsv
{
	[CsvColumn(0, "ID", "int", "a", "")]
	public int id;

	[CsvColumn(1, "备注", "string", "n", "")]
	public string name;

	[CsvColumn(2, "所属场景", "int", "c", "")]
	public int sceneId;

	[CsvColumn(3, "所属分区", "int", "c", "")]
	public int sceneAreaId;

	[CsvColumn(4, "默认战斗id", "int", "c", "")]
	public int battleId;

	[CsvColumn(5, "中心点", "list<float>", "a", "")]
	public string centerPos;

	[CsvColumn(6, "区域Box半径", "int", "c", "")]
	public int boxRadius;

	[CsvColumn(7, "区域Box高度", "int", "c", "")]
	public int boxHeight;

	[CsvColumn(8, "物件隐藏半径", "int", "c", "")]
	public int hideRadius;

	[CsvColumn(9, "战场bgm", "string", "c", "")]
	public string bgm;

	[CsvColumn(10, "战场类型", "int", "c", "")]
	public int zoneType;

	[CsvColumn(11, "关卡序列号", "int", "c", "")]
	public int areaLevelCollectId;

	[CsvColumn(12, "吸地标识", "int", "n", "")]
	public int alignNavMesh;
}
