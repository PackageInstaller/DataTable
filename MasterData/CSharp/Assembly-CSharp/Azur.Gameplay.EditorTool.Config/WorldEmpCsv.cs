using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("world_emp", CsvType.Designer)]
public class WorldEmpCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "名称", "string", "C", "")]
	public string name;

	[CsvColumn(2, "所属场景", "int", "C", "")]
	public int sceneId;

	[CsvColumn(3, "坐标", "list<float>", "A", "")]
	public string position;

	[CsvColumn(4, "方向", "list<float>", "C", "")]
	public string rotation;

	[CsvColumn(5, "概率", "int", "C", "")]
	public int probability;

	[CsvColumn(6, "冷却时间", "int", "C", "")]
	public int cdTime;

	[CsvColumn(7, "描述", "string", "N", "")]
	public string desc;

	[CsvColumn(8, "执行数据", "string", "C", "")]
	public string actionTempList;
}
