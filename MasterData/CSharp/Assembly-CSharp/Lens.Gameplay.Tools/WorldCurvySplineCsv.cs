namespace Lens.Gameplay.Tools;

[CsvTable("world_curvy_spline", CsvType.Designer)]
public class WorldCurvySplineCsv
{
	[CsvColumn(0, "ID", "int", "c", "")]
	public int id;

	[CsvColumn(1, "区域名", "langstring", "c", "")]
	public string name;

	[CsvColumn(2, "所属场景", "int", "c", "")]
	public int sceneId;

	[CsvColumn(3, "片段数据", "list<list<float>>", "c", "")]
	public string curvySplineSegment;

	[CsvColumn(4, "关卡序列号", "int", "c", "")]
	public int areaLevelCollectId;

	[CsvColumn(5, "动画数据", "string", "c", "")]
	public string animationCurve;

	[CsvColumn(6, "吸地标识", "int", "n", "")]
	public int alignNavMesh;
}
