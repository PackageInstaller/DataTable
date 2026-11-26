using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_object", CsvType.Designer)]
public class HomeObjectCsv
{
	[CsvColumn(0, "物件ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "名称", "langstring", "A", "")]
	public string objName;

	[CsvColumn(2, "资源位置", "string", "C", "")]
	public string objResouce;

	[CsvColumn(3, "图标", "resource(HomeBuilding)", "C", "")]
	public string objIcon;

	[CsvColumn(4, "逻辑类型", "list<int>", "A", "")]
	public string objType;

	[CsvColumn(5, "描述", "string", "A", "")]
	public string objDesc;

	[CsvColumn(6, "层级", "int", "A", "")]
	public int objLevel;

	[CsvColumn(7, "稀有度", "int", "A", "")]
	public int objRare;

	[CsvColumn(8, "物件占地面积", "list<int>", "A", "")]
	public string homeItemSize;

	[CsvColumn(9, "实体偏移量", "list<float>", "C", "")]
	public string objOffset;

	[CsvColumn(10, "包围盒参数", "list<float>", "A", "")]
	public string objSize;

	[CsvColumn(11, "宠物占地参数", "list<int>", "A", "")]
	public string petAreaSize;

	[CsvColumn(12, "草皮消除参数", "list<float>", "A", "")]
	public string grassEraseSize;

	[CsvColumn(13, "建筑名称显示偏移", "list<float>", "A", "")]
	public string objNameOffset;

	[CsvColumn(14, "所属位置", "int", "A", "")]
	public int locationStyle;

	[CsvColumn(15, "工作技能目标点平面x, y,来源方向", "list<float>", "A", "")]
	public string skillWorkTarget;

	[CsvColumn(16, "说明", "string", "A", "")]
	public string _desc;

	[CsvColumn(17, "各建筑升级镜头点位", "list<float>", "C", "")]
	public string buildingLens;

	[CsvColumn(18, "各建筑打开界面镜头点位", "list<float>", "C", "")]
	public string buildingLensMainUI;

	[CsvColumn(19, "start", "string", "N", "")]
	public string start;

	[CsvColumn(20, "end", "string", "N", "")]
	public string end;

	[CsvColumn(21, "region", "string", "N", "")]
	public string region;
}
