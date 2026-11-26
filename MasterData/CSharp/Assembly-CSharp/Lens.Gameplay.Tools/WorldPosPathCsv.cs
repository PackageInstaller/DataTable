namespace Lens.Gameplay.Tools;

[CsvTable("world_pos_path", CsvType.Designer)]
public class WorldPosPathCsv
{
	[CsvColumn(0, "ID", "int", "a", "")]
	public int id;

	[CsvColumn(1, "区域名", "langstring", "n", "")]
	public string name;

	[CsvColumn(2, "所属场景", "int", "a", "")]
	public int sceneId;

	[CsvColumn(3, "数据类型", "int", "a", "")]
	public int type;

	[CsvColumn(4, "区域类型", "int", "a", "")]
	public int areaType;

	[CsvColumn(5, "位置点", "list<float>", "a", "")]
	public string posPoint;

	[CsvColumn(6, "旋转", "list<float>", "a", "")]
	public string posRot;

	[CsvColumn(7, "区域位置", "list<float>", "a", "")]
	public string areaPos;

	[CsvColumn(8, "顶点数据", "list<list<float>>", "a", "")]
	public string vertices;

	[CsvColumn(9, "路径数据", "list<list<float>>", "a", "")]
	public string pathPoint;

	[CsvColumn(10, "自定义组", "int", "a", "")]
	public int group;

	[CsvColumn(11, "自定义组内索引", "int", "a", "")]
	public int index;
}
