using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_building", CsvType.Designer)]
public class HomeBuildingCsv
{
	[CsvColumn(0, "建筑ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "建筑组ID", "int", "A", "")]
	public int groupId;

	[CsvColumn(2, "物件ID", "int", "A", "")]
	public int objId;

	[CsvColumn(3, "建筑中物件ID", "int", "A", "")]
	public int upgradeObjId;

	[CsvColumn(4, "等级", "int", "A", "")]
	public int level;

	[CsvColumn(5, "名称", "langstring", "A", "")]
	public string name;

	[CsvColumn(6, "像素序列帧ID", "int", "C", "")]
	public int frameTexture;

	[CsvColumn(7, "静态像素Icon", "resource(HomeBuilding)", "C", "")]
	public string buildingPixelIcon;

	[CsvColumn(8, "建筑描述", "langstring", "A", "")]
	public string desc;

	[CsvColumn(9, "效果描述", "langstring", "C", "")]
	public string desc_2;

	[CsvColumn(10, "相比上级提升效果文本", "list<langstring>", "C", "")]
	public string upgradeDesc;

	[CsvColumn(11, "上级升到本级条件", "list<condition>", "A", "")]
	public string upgradeCondition;

	[CsvColumn(12, "上级升到本级消耗材料", "reward", "A", "")]
	public string material;

	[CsvColumn(13, "建造消耗时间", "int", "A", "")]
	public int time;

	[CsvColumn(14, "建造获得科技经验值", "dict<int,int>", "A", "")]
	public string technologyExp;

	[CsvColumn(15, "升级后下一级建筑ID", "int", "A", "")]
	public int nextLevel;

	[CsvColumn(16, "堆叠上限 一堆多少个为空 无上限", "int", "C", "")]
	public int stackNum;

	[CsvColumn(17, "槽位数量", "int", "A", "")]
	public int slotNumber;

	[CsvColumn(18, "食槽上限", "int", "A", "")]
	public int trough;

	[CsvColumn(19, "是否显示名称", "bool", "C", "")]
	public bool isShowName;

	[CsvColumn(20, "宿舍入住上限", "int", "A", "")]
	public int dormCharacterNum;

	[CsvColumn(21, "宿舍像素资源（小）用于宿舍管理", "resource(HomeBuilding)", "C", "")]
	public string dormPixelIconSmall;

	[CsvColumn(22, "宿舍像素资源（大）用于宿舍入住", "resource(HomeBuildingTexture)", "C", "")]
	public string dormPixelIconBig;

	[CsvColumn(23, "建造经验值（废弃）", "int", "A", "")]
	public int exp;

	[CsvColumn(24, "繁荣度（废弃）", "int", "A", "")]
	public int prosperity;

	[CsvColumn(25, "路径（废弃）", "string", "A", "")]
	public string path;

	[CsvColumn(26, "参数（废弃）", "dict<string,string>", "A", "")]
	public string param;

	[CsvColumn(27, "对应的资源点ID（废弃）", "int", "A", "")]
	public int ouput;

	[CsvColumn(28, "元素货币持有上限提升货币id（currency表）#上限增加量货币id（currency表）#上限增加量", "list<list<int>>", "A", "")]
	public string elementalCurrencyLimitIncrease;

	[CsvColumn(29, "是否有摆放弹出功能", "bool", "C", "")]
	public bool isPopout;

	[CsvColumn(30, "弹出判定尺寸", "list<int>", "C", "")]
	public string popoutSize;

	[CsvColumn(31, "宿舍角色头像偏移值", "list<float>", "C", "")]
	public string dormAvatarPos;

	[CsvColumn(32, "start", "string", "N", "")]
	public string start;

	[CsvColumn(33, "end", "string", "N", "")]
	public string end;

	[CsvColumn(34, "region", "string", "N", "")]
	public string region;
}
