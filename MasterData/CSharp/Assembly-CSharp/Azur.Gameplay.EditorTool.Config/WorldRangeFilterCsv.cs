using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("world_range_filter", CsvType.Designer)]
public class WorldRangeFilterCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "名称", "string", "C", "")]
	public string name;

	[CsvColumn(2, "备注", "string", "C", "")]
	public string note;

	[CsvColumn(3, "中心点", "string", "C", "")]
	public string centerPoints;

	[CsvColumn(4, "范围", "string", "C", "")]
	public string ranges;

	[CsvColumn(5, "筛选", "string", "C", "")]
	public string filters;

	[CsvColumn(6, "筛选数据", "string", "C", "")]
	public string filterData;

	[CsvColumn(7, "移动目标", "string", "C", "")]
	public string pos;

	[CsvColumn(8, "筛选点模板名字", "string", "C", "")]
	public string templateName;

	[CsvColumn(9, "筛选点说明", "string", "C", "")]
	public string filterDesc;

	[CsvColumn(10, "目标点说明", "string", "C", "")]
	public string posDesc;
}
