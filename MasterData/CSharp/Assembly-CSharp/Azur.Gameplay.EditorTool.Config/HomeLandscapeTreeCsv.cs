using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_landscape_tree", CsvType.Designer)]
public class HomeLandscapeTreeCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "景观树阶段", "int", "A", "")]
	public int landscapeTreeStage;

	[CsvColumn(2, "景观树名称", "langstring", "C", "")]
	public string landscapeName;

	[CsvColumn(3, "达到该阶段所需成长进度", "int", "A", "")]
	public int upNeedschedule;

	[CsvColumn(4, "layer名", "string", "A", "")]
	public string landscapeLayer;

	[CsvColumn(5, "其他物件", "list<int>", "A", "")]
	public string otherResource;

	[CsvColumn(6, "剧情ID", "int", "A", "")]
	public int storyId;

	[CsvColumn(7, "备注", "", "N", "")]
	public string _comment;

	[CsvColumn(8, "start", "string", "N", "")]
	public string start;

	[CsvColumn(9, "end", "string", "N", "")]
	public string end;

	[CsvColumn(10, "region", "string", "N", "")]
	public string region;
}
