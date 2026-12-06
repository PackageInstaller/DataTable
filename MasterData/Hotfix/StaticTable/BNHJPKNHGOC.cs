using System.ComponentModel;

public enum BNHJPKNHGOC
{
	None = 0,
	[Description("单体基础效果")]
	Single = 1,
	[Description("群体基础效果")]
	Mulity = 2,
	[Description("生成召唤物")]
	SummonCreate = 3,
	[Description("移除召唤物")]
	SummonRemove = 4,
	[Description("召唤法术场")]
	MagicFieldCreate = 5,
	[Description("主动自身传送到指定点或范围")]
	TranslateSelf2AssignArea = 6,
	[Description("主动非自身传送到指定点或范围")]
	TranslateTarget2AssignArea = 7,
	[Description("冲锋")]
	Charge = 8,
	[Description("召唤掩体")]
	CoverCreate = 9,
	[Description("生成或删除互动物件")]
	InteractionCreate = 10,
	[Description("随机排序效果")]
	SortedRandom = 13,
	[Description("法术场清除")]
	MagicFieldClear = 14,
	[Description("无表演的瞬发技能")]
	NoMotionInstant = 15,
	[Description("法术场释放的技能")]
	MagicFieldSkill = 16,
	[Description("法术场交互技能")]
	MagicFieldTriggerSkill = 17,
	[Description("生成镜像")]
	MirageCreate = 18,
	[Description("引用子结构技能")]
	ReferencePartBodySkill = 19,
	[Description("翻滚")]
	Roll = 20,
	[Description("群体基础效果（依次释放）")]
	MultiplySequence = 21,
	[Description("路径爆破")]
	PathExplosion = 22,
	[Description("停留爆破")]
	CircularExplosion = 23,
	[Description("冲锋传送")]
	SmashCharge = 24,
	[Description("傀儡施法")]
	DummyCastSkill = 25,
	[Description("无敌斩")]
	Omnislash = 26,
	[Description("闪电链")]
	ThunderLink = 27,
	[Description("黑闪电充能普攻")]
	OTS14NormalCharge = 28,
	[Description("黑闪电主被动")]
	OTS14Passive = 29,
	[Description("黑闪电子被动")]
	OTS14SubPassive = 30,
	[Description("可被阻挡的群体技能")]
	BlockedAoeSkill = 31,
	[Description("齐射")]
	VolleyFire = 32,
	[Description("弹射攻击")]
	Ricochet = 33,
	[Description("普攻齐射")]
	SalvoFire = 34
}
