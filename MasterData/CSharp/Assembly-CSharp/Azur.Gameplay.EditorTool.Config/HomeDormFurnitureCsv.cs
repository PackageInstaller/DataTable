using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("home_dorm_furniture", CsvType.Designer)]
public class HomeDormFurnitureCsv
{
	[CsvColumn(0, "itemid", "int", "A", "")]
	public int id;

	[CsvColumn(1, "名字", "langstring", "C", "")]
	public string name;

	[CsvColumn(2, "对应角色", "int", "A", "")]
	public int heroId;

	[CsvColumn(3, "LookAt是否开启", "bool", "C", "")]
	public bool isLookatOpen;

	[CsvColumn(4, "是否为家具", "bool", "A", "")]
	public bool isFurniture;

	[CsvColumn(5, "家具商店用ICON", "resource(HomeFurnitureM)", "C", "")]
	public string shopIcon;

	[CsvColumn(6, "家具商店购买弹窗用pic", "resource(HomeFurnitureShop)", "C", "")]
	public string shopPic;

	[CsvColumn(7, "物件ID（home_obj）", "int", "C", "")]
	public int objId;

	[CsvColumn(8, "交互状态idle动画名称（角色）", "string", "C", "")]
	public string interactIdleAnimateName;

	[CsvColumn(9, "角色和家具交互时家具动作蒙太奇名称", "string", "C", "")]
	public string furnitureMontageName;

	[CsvColumn(10, "交互状态角色和家具的位置偏移（Pz|Py|-Px）", "list<float>", "C", "")]
	public string interactPos;

	[CsvColumn(11, "家具生成位置参数（Px|Py|Pz|Rx|Ry|Rz）", "list<float>", "C", "")]
	public string pos;

	[CsvColumn(12, "双人互动家具机位ID", "list<int>", "A", "")]
	public string cameraId;

	[CsvColumn(13, "家具交互权重", "int", "A", "")]
	public int interactWeight;

	[CsvColumn(14, "好感度", "int", "A", "")]
	public int value;

	[CsvColumn(15, "交互类型=1单人=2双人=0不可交互=3洗澡=4睡觉=5浴帘拉起=6浴帘放下", "int", "C", "")]
	public int type;

	[CsvColumn(16, "默认交互fragID", "int", "C", "")]
	public int defaultFragId;

	[CsvColumn(17, "大世界fragID", "int", "C", "")]
	public int worldFragId;

	[CsvColumn(18, "宿舍编辑器ID", "int", "C", "")]
	public int editorId;

	[CsvColumn(19, "交互点位", "list<int>", "C", "")]
	public string interactPoint;

	[CsvColumn(20, "对应白天场景", "int", "C", "")]
	public int sceneId;

	[CsvColumn(21, "start", "string", "N", "")]
	public string start;

	[CsvColumn(22, "end", "string", "N", "")]
	public string end;

	[CsvColumn(23, "region", "string", "N", "")]
	public string region;
}
