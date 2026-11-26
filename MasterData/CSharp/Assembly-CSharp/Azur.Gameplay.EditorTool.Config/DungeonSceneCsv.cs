using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("dungeon_scene", CsvType.Designer)]
public class DungeonSceneCsv
{
	[CsvColumn(0, "场景ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "mapID", "int", "A", "")]
	public int mapId;

	[CsvColumn(3, "关卡备注", "langstring", "N", "")]
	public string dungeonRemark;

	[CsvColumn(4, "胜利条件(指定事件ID）", "string", "A", "")]
	public string victoryCondition;

	[CsvColumn(5, "蓝图id", "int", "A", "")]
	public int blueprintId;

	[CsvColumn(6, "参数", "dict<string,float>", "A", "")]
	public string param;

	[CsvColumn(7, "字符串参数", "dict<string,string>", "A", "")]
	public string stringParam;

	[CsvColumn(8, "ListInt参数", "list<int>", "A", "")]
	public string listIntParam;

	[CsvColumn(9, "整数型参数", "dict<string,int> ", "A", "")]
	public string intParam;

	[CsvColumn(10, "BOOL型参数", "dict<string,bool> ", "A", "")]
	public string boolParam;

	[CsvColumn(11, "碰撞类型_2玩家_4小怪_8 boss_16小宠物_32大宠物_64 小障碍物_128大障碍物_256地表_512墙壁_1024穿透", "int", "C", "")]
	public int collisionType;

	[CsvColumn(12, "挑战目标组", "int", "C", "")]
	public int challengeGroup;

	[CsvColumn(13, "额外参数", "dict<string,string>", "C", "")]
	public string extraParam;

	[CsvColumn(14, "试用编队ID", "int", "C", "")]
	public int trialsId;
}
