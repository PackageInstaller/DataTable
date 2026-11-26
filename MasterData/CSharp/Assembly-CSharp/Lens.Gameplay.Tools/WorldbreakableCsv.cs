namespace Lens.Gameplay.Tools;

[CsvTable("worldbreakable/worldbreakable_100", CsvType.Designer)]
public class WorldbreakableCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "_describe", "string", "A", "")]
	public string _describe;

	[CsvColumn(2, "所属城市Id", "int", "A", "")]
	public int cityId;

	[CsvColumn(3, "obj类型", "int", "A", "")]
	public int type;

	[CsvColumn(4, "spawnerId", "int", "A", "")]
	public int spawnerId;

	[CsvColumn(5, "是否服务器同步", "int", "A", "")]
	public int serverSync;

	[CsvColumn(6, "路径", "string", "C", "")]
	public string path;

	[CsvColumn(7, "Position", "list<float>", "C", "")]
	public string position;

	[CsvColumn(8, "Rotation", "list<float>", "C", "")]
	public string rotation;

	[CsvColumn(9, "Scale", "float", "C", "")]
	public float scale;
}
