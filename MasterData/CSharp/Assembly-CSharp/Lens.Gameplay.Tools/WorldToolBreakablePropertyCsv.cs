using System.Collections.Generic;

namespace Lens.Gameplay.Tools;

[CsvTable("tools/world_tools_breakable_property", CsvType.Designer)]
public class WorldToolBreakablePropertyCsv
{
	[CsvColumn(0, "ID", "int", "c", "")]
	public int id;

	[CsvColumn(1, "备注", "string", "c", "")]
	public string desc;

	[CsvColumn(2, "类型", "int", "c", "")]
	public int type;

	[CsvColumn(3, "fbx原路径", "string", "c", "")]
	public string originFbxPath;

	[CsvColumn(4, "是否导出fbx", "int", "c", "")]
	public int refreshFbx;

	[CsvColumn(5, "houdini破碎策略", "int", "c", "")]
	public int fracture_type;

	[CsvColumn(6, "houdini破碎策略", "int", "c", "")]
	public int fracture_level;

	[CsvColumn(7, "houdini树叶分块数", "int", "c", "")]
	public int fracture_counts;

	[CsvColumn(8, "阻挡碰撞类型", "int", "c", "")]
	public int colliderType;

	[CsvColumn(9, "box碰撞大小", "list<float>", "c", "")]
	public List<float> colliderSize;

	[CsvColumn(10, "参数", "list<string>", "c", "")]
	public List<string> meshParam;

	[CsvColumn(11, "受击碰撞大小", "list<float>", "c", "")]
	public List<float> hitColliderSize;

	[CsvColumn(12, "需要生成的prefab列表", "list<string>", "c", "")]
	public List<string> prefabList;

	[CsvColumn(13, "不绑定特效", "int", "c", "")]
	public int buBindEffect;
}
