using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_stage", CsvType.Designer)]
public class HomeStageCsv
{
	[CsvColumn(0, "家园阶段ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "解锁条件", "list<condition>", "A", "")]
	public string unlockCondition;

	[CsvColumn(2, "显示预制体资源ID（worldmap701ID)", "list<int>", "A", "")]
	public string objectId;

	[CsvColumn(3, "显示预制体区域层级名称", "list<string>", "A", "")]
	public string objectLayerName;

	[CsvColumn(4, "其他物件", "list<int>", "A", "")]
	public string otherResource;

	[CsvColumn(5, "start", "string", "N", "")]
	public string start;

	[CsvColumn(6, "end", "string", "N", "")]
	public string end;

	[CsvColumn(7, "region", "string", "N", "")]
	public string region;
}
