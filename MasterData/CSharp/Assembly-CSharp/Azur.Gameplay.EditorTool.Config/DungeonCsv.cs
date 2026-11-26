using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("dungeon", CsvType.Designer)]
public class DungeonCsv
{
	[CsvColumn(0, "关卡ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "关卡组ID", "int", "A", "")]
	public int groupId;

	[CsvColumn(3, "关卡组名称", "langstring", "N", "")]
	public string dungeonGroupName;

	[CsvColumn(4, "副本入口ID", "int", "C", "")]
	public int doorId;

	[CsvColumn(5, "怪物等级", "int", "A", "")]
	public int diffType;

	[CsvColumn(6, "关卡组内排序", "int", "A", "")]
	public int dungeonGroupOrder;

	[CsvColumn(7, "关卡组内标签文本", "langstring", "C", "")]
	public string dungeonGroupTag;

	[CsvColumn(8, "副本类型", "int", "A", "")]
	public int dungeonType;

	[CsvColumn(9, "副本系统类型", "int", "A", "")]
	public int dungeonSystemType;

	[CsvColumn(10, "即时进战", "int", "A", "")]
	public int enterBattle;

	[CsvColumn(11, "即时进战怪物", "list<int>", "A", "")]
	public string battleEnemy;

	[CsvColumn(12, "拓展参数", "dict<int,int> ", "A", "")]
	public string expandParams;

	[CsvColumn(13, "是否启用随机副本", "int", "A", "")]
	public int dungeonRandomAvailable;

	[CsvColumn(14, "副本名", "langstring", "C", "")]
	public string name;

	[CsvColumn(15, "副本解锁条件", "string", "A", "")]
	public string unlockCondition;

	[CsvColumn(16, "关卡描述", "langstring", "C", "")]
	public string description;

	[CsvColumn(17, "推荐等级", "int", "C", "")]
	public int showLevel;

	[CsvColumn(18, "开放时间类型", "int", "A", "")]
	public int openType;

	[CsvColumn(19, "开放时间类型参数", "list<int>", "A", "")]
	public string openTypeParam;

	[CsvColumn(20, "任务类型", "int", "A", "")]
	public int type;

	[CsvColumn(21, "胜利条件(指定事件ID）", "string", "A", "")]
	public string victoryCondition;

	[CsvColumn(22, "失败条件(指定事件ID）", "string", "A", "")]
	public string failCondition;

	[CsvColumn(23, "挑战任务", "string", "A", "")]
	public string challenge;

	[CsvColumn(24, "挑战任务描述", "list<langstring>", "C", "")]
	public string challengeDes;

	[CsvColumn(25, "挑战任务奖励", "list<int>", "A", "")]
	public string challengeReward;

	[CsvColumn(26, "消耗体力", "int", "A", "")]
	public int needPower;

	[CsvColumn(27, "关卡首通奖励", "reward", "A", "")]
	public string firstLoot;

	[CsvColumn(28, "体力宝箱id(废弃)", "int", "A", "")]
	public int loot;

	[CsvColumn(29, "关卡掉落显示(废弃)", "reward", "C", "")]
	public string lootShowing;

	[CsvColumn(30, "up时间(废弃)", "list<int>", "A", "")]
	public string upDuration;

	[CsvColumn(31, "up次数(废弃)", "int", "A", "")]
	public int upTime;

	[CsvColumn(32, "up掉落(废弃)", "int", "A", "")]
	public int upLoot;

	[CsvColumn(33, "当UP时每周免体力次数", "int", "A", "")]
	public int weeklyFreeTime;

	[CsvColumn(34, "账号经验", "int", "A", "")]
	public int userExp;

	[CsvColumn(35, "关卡主要敌人", "list<list<int>>", "C", "")]
	public string enemy;

	[CsvColumn(36, "关卡出生位置", "list<float>", "A", "")]
	public string position;

	[CsvColumn(37, "默认时间", "int", "A", "")]
	public int defaultTime;

	[CsvColumn(38, "时间流逝速度倍数", "int", "A", "")]
	public int timePassAvailable;

	[CsvColumn(39, "是否允许骑乘", "int", "A", "")]
	public int mountAvailable;

	[CsvColumn(40, "摄像机距离(废弃)", "float", "C", "")]
	public float cameraDistance;

	[CsvColumn(41, "摄像机垂直夹角(废弃)", "float", "C", "")]
	public float cameraVerticalAngle;

	[CsvColumn(42, "摄像机水平夹角(废弃)", "float", "C", "")]
	public float cameraHorizontalAngle;

	[CsvColumn(43, "sceneID", "list<int>", "S", "")]
	public string dengeonSceneID;

	[CsvColumn(44, "随机场景数量", "int", "A", "")]
	public int dungeonRandomScene;

	[CsvColumn(45, "玩法内排序ID", "int", "A", "")]
	public int gameplayID;

	[CsvColumn(46, "怪物难度倍率系数", "list<list<int>>", "A", "")]
	public string difficultIndex;
}
