using System.Collections.Generic;

namespace Lens.Gameplay.Tools;

[CsvTable("tools/world_tools_breakable_property", CsvType.Designer)]
public class WorldToolsBreakablePropertyCsv
{
	[CsvColumn(0, "ID", "int", "C", "")]
	public int id;

	[CsvColumn(1, "备注", "string", "C", "")]
	public string desc;

	[CsvColumn(2, "类型", "int", "C", "")]
	public int type;

	[CsvColumn(3, "fbx原路径", "string", "C", "")]
	public string originFbxPath;

	[CsvColumn(4, "是否导出fbx", "int", "C", "")]
	public int refreshFbx;

	[CsvColumn(5, "houdini破碎策略", "int", "C", "")]
	public int fracture_type;

	[CsvColumn(6, "houdini分块等级", "int", "C", "")]
	public int fracture_level;

	[CsvColumn(7, "houdini树叶分块数", "int", "C", "")]
	public int fracture_counts;

	[CsvColumn(8, "阻挡碰撞类型", "int", "C", "")]
	public int colliderType;

	[CsvColumn(9, "box碰撞大小", "list<float>", "C", "")]
	public List<float> colliderSize;

	[CsvColumn(10, "参数", "list<string>", "C", "")]
	public List<string> meshParam;

	[CsvColumn(11, "受击碰撞大小", "list<float>", "C", "")]
	public List<float> hitColliderSize;

	[CsvColumn(12, "需要生成的prefab列表", "list<string>", "C", "")]
	public List<string> prefabList;

	[CsvColumn(13, "不绑定特效", "int", "C", "")]
	public int buBindEffect;

	[CsvColumn(14, "闪光特效高度", "float", "C", "")]
	public float effectHeight;

	[CsvColumn(15, "使用高性能碰撞检测", "int", "C", "")]
	public int useMeshColliderConvex;
}
