using UnityEngine;

namespace Lens.Gameplay.Tools;

[CsvTable("worldmap/worldmap_1", CsvType.Designer)]
public class WorldMapCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "所属城市Id", "int", "A", "")]
	public int cityId;

	[CsvColumn(2, "备注", "string", "N", "")]
	public string _describe;

	[CsvColumn(3, "Position", "list<float>", "A", "")]
	public Vector3 position;

	[CsvColumn(4, "Rotation", "list<float>", "A", "")]
	public Vector3 rotation;

	[CsvColumn(5, "缩放", "float", "C", "")]
	public float scale;

	[CsvColumn(6, "关联spawner", "int", "A", "")]
	public int spawnerId;

	[CsvColumn(7, "拓展id", "int", "A", "")]
	public int expandId;

	[CsvColumn(8, "扩展参数", "\"dict<string,string>\"", "A", "")]
	public string expandParams;

	[CsvColumn(9, "行为树配置", "int", "C", "")]
	public int aiTree;

	[CsvColumn(10, "蓝图", "int", "C", "")]
	public int blueprint;

	[CsvColumn(11, "状态机", "int", "C", "")]
	public int fsm;

	[CsvColumn(12, "击杀奖励", "list<int>", "A", "")]
	public string statusReward;

	[CsvColumn(13, "阶段奖励", "\"dict<int,string>\"", "S", "")]
	public string stepRewards;

	[CsvColumn(14, "创建条件", "list<condition>", "A", "")]
	public string appearCond;

	[CsvColumn(15, "删除条件", "list<condition>", "A", "")]
	public string disappearCond;

	[CsvColumn(16, "通用筛选tag", "list<int>", "A", "")]
	public string commonTag;

	[CsvColumn(17, "是否是全图可见", "int", "A", "")]
	public int allBlockShow;

	[CsvColumn(18, "结束状态", "int", "C", "")]
	public int keepOnComplete;

	[CsvColumn(19, "交互选项", "list<int>", "C", "")]
	public string interactOptions;

	[CsvColumn(20, "交互覆写参数", "list<list<string>>", "A", "")]
	public string interactOverrideParams;

	[CsvColumn(21, "地图标记点", "int", "A", "")]
	public int filterMark;

	[CsvColumn(22, "随机事件id", "int", "C", "")]
	public int randomEvtId;

	[CsvColumn(23, "初始状态（0 = 初始出现；默认0可以不配）", "int", "A", "")]
	public int initStatus;

	[CsvColumn(24, "是否默认完成", "int", "A", "")]
	public int initialCompleteState;

	[CsvColumn(25, "世界区域Id", "list<int>", "A", "")]
	public string worldAreaIds;

	[CsvColumn(27, "start", "string", "N", "")]
	public string start;

	[CsvColumn(28, "end", "string", "N", "")]
	public string end;

	[CsvColumn(29, "region", "string", "N", "")]
	public string region;
}
