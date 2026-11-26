using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("world_breakable_template", CsvType.Designer)]
public class WorldBreakableTemplateCsv
{
	[CsvColumn(0, "ID", "int", "A", "")]
	public int id;

	[CsvColumn(1, "备注", "string", "N", "")]
	public string _note;

	[CsvColumn(2, "抖动速度", "float", "C", "")]
	public float speed;

	[CsvColumn(3, "抖动持续时间", "float", "C", "")]
	public float duration;

	[CsvColumn(4, "抖动幅度", "float", "C", "")]
	public float amount;

	[CsvColumn(5, "闪烁开启(1标识开启)", "int", "C", "")]
	public int useBlink;

	[CsvColumn(6, "闪烁颜色(RGB)", "string", "C", "")]
	public string blinkColor;

	[CsvColumn(7, "闪烁强度", "float", "C", "")]
	public float blinkRange;

	[CsvColumn(8, "阶段破碎音效", "string", "C", "")]
	public string mediaPack;

	[CsvColumn(9, "受击音效", "string", "C", "")]
	public string mediaPackAttack;

	[CsvColumn(10, "特效所在高度", "float", "C", "")]
	public float mediaPackOffset;

	[CsvColumn(11, "重力速度", "float", "C", "")]
	public float Gravity;

	[CsvColumn(12, "破碎衰减速度", "float", "C", "")]
	public float Shrink;

	[CsvColumn(13, "受空气阻力影响", "float", "C", "")]
	public float YForceSpeed;

	[CsvColumn(14, "质量影响", "float", "C", "")]
	public float MessChaos;

	[CsvColumn(15, "破坏造成的冲击速度最小值", "float", "C", "")]
	public float ForceMin;

	[CsvColumn(16, "破坏造成的冲击速度最大值", "float", "C", "")]
	public float ForceMax;

	[CsvColumn(17, "破坏冲击最小旋转角度", "float", "C", "")]
	public float RForceMin;

	[CsvColumn(18, "破坏冲击最大旋转角度", "float", "C", "")]
	public float RForceMax;

	[CsvColumn(19, "最大可破坏阶段", "float", "C", "")]
	public float allStep;

	[CsvColumn(20, "阶段血量列表", "string", "A", "")]
	public string AllBloodList;

	[CsvColumn(21, "武器伤害列表", "string", "C", "")]
	public string AllWeaponDamage;

	[CsvColumn(22, "劣势武器列表", "string", "C", "")]
	public string DisWeapon;

	[CsvColumn(23, "优势武器列表", "string", "C", "")]
	public string AdvWeapon;

	[CsvColumn(24, "攻击周期", "float", "C", "")]
	public float canAttackCD;

	[CsvColumn(25, "常驻特效", "string", "C", "")]
	public string EffectLoopName;

	[CsvColumn(26, "常驻特效消失", "string", "C", "")]
	public string EffectHitName;

	[CsvColumn(27, "可破坏物类型", "int", "C", "")]
	public int breakableType;

	[CsvColumn(28, "劣势元素列表", "string", "C", "")]
	public string disElemental;

	[CsvColumn(29, "优势元素列表", "string", "C", "")]
	public string advElemental;

	[CsvColumn(30, "正确技能槽位", "int", "C", "")]
	public int rightSkillId;

	[CsvColumn(31, "错误技能槽位", "int", "C", "")]
	public int wrongSkillId;

	[CsvColumn(32, "浮点型参数", "dict<string,float>", "C", "")]
	public string param;

	[CsvColumn(33, "字符串参数", "dict<string,string>", "C", "")]
	public string stringParam;

	[CsvColumn(34, "整数型参数", "dict<string,int> ", "C", "")]
	public string intParam;

	[CsvColumn(35, "BOOL型参数", "dict<string,boolean> ", "C", "")]
	public string boolParam;

	[CsvColumn(36, "使用工具", "int", "A", "")]
	public int toolTypeID;

	[CsvColumn(37, "物件距离", "float", "C", "")]
	public float ItemDistance;

	[CsvColumn(38, "击打距离折算", "float", "C", "")]
	public float AttackForceScale;

	[CsvColumn(39, "击中点Y轴偏移", "float", "C", "")]
	public float AttackYDelta;

	[CsvColumn(40, "特效缩放大小", "float", "C", "")]
	public float mediaPackScale;
}
