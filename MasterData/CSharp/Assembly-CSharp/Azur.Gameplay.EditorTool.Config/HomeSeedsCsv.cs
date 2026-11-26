using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_seeds", CsvType.Designer)]
public class HomeSeedsCsv
{
	[CsvColumn(0, "种子ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "对应田地类型", "list<int>", "A", "")]
	public string fieldType;

	[CsvColumn(2, "作物类型", "int", "A", "")]
	public int cropType;

	[CsvColumn(3, "作物名称", "langstring", "C", "")]
	public string cropName;

	[CsvColumn(4, "作物品阶", "int", "A", "")]
	public int cropStar;

	[CsvColumn(5, "下个品质对应种子ID", "int", "A", "")]
	public int nextLevelSeedId;

	[CsvColumn(6, "作物种植解锁", "list<condition>", "A", "")]
	public string cropUnlockCondition;

	[CsvColumn(7, "产出类型", "int", "A", "")]
	public int harvestType;

	[CsvColumn(8, "产出数量显示", "langstring", "C", "")]
	public string numShow;

	[CsvColumn(9, "掉落类型", "int", "A", "")]
	public int dropType;

	[CsvColumn(10, "产出作物", "list<int>", "A", "")]
	public string homeDropId;

	[CsvColumn(11, "升阶配置", "list<int>", "A", "")]
	public string upgrade;

	[CsvColumn(12, "升阶产出配置", "list<int>", "A", "")]
	public string harvestUpgrade;

	[CsvColumn(13, "惊喜产出配置", "list<int>", "A", "")]
	public string harvestSurprise;

	[CsvColumn(14, "取消种植返还道具", "reward", "A", "")]
	public string cancelWithdraw;

	[CsvColumn(15, "产出同阶种子", "list<int>", "A", "")]
	public string homeDropSeedId;

	[CsvColumn(16, "产出下一阶种子", "list<int>", "A", "")]
	public string homeDropNextSeedId;

	[CsvColumn(17, "生长需水量", "int", "A", "")]
	public int needWater;

	[CsvColumn(18, "果树周期需水量", "list<int>", "A", "")]
	public string needWaterCycle;

	[CsvColumn(19, "播种获得心得经验值", "dict<int,int>", "A", "")]
	public string technologyExpSow;

	[CsvColumn(20, "收获获得科技经验值", "dict<int,int>", "A", "")]
	public string technologyExp;

	[CsvColumn(21, "掉落物路径", "resource(HomeDropModel)", "C", "")]
	public string dropPath;

	[CsvColumn(22, "掉落物偏移", "list<list<float>>", "C", "")]
	public string dropOffset;

	[CsvColumn(23, "占地面积", "list<int>", "A", "")]
	public string homeItemSize;

	[CsvColumn(24, "种子阶段ID", "int", "A", "")]
	public int seedParam;

	[CsvColumn(25, "幼苗阶段ID(home_obj表的ID/阶段时长（秒）)", "list<list<int>>", "A", "")]
	public string growParam;

	[CsvColumn(26, "成熟准备阶段(home_obj表的ID/阶段时长（秒）)", "list<int>", "A", "")]
	public string preHarvestParam;

	[CsvColumn(27, "成熟阶段（home_obj表的ID）", "int", "A", "")]
	public int harvestParam;

	[CsvColumn(28, "黄金成熟植株（home_obj表的ID）", "int", "A", "")]
	public int goldHarvestParam;

	[CsvColumn(29, "总时长秒（注释用）", "int", "N", "")]
	public int time_note;

	[CsvColumn(30, "总时长分（注释用）", "int", "N", "")]
	public int time_note2;

	[CsvColumn(31, "start", "string", "N", "")]
	public string start;

	[CsvColumn(32, "end", "string", "N", "")]
	public string end;

	[CsvColumn(33, "region", "string", "N", "")]
	public string region;
}
