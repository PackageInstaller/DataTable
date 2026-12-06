using System.ComponentModel;

public enum PJMGLJMCBAL
{
	None = 0,
	[Description("伤害")]
	Hurt = 1,
	[Description("稳态伤害")]
	Suppress = 2,
	[Description("治疗")]
	Heal = 3,
	[Description("意志回复")]
	WillRecover = 4,
	[Description("产生buff")]
	Buff = 5,
	[Description("buff驱散")]
	BuffDispel = 6,
	[Description("导染变化")]
	Potential = 7,
	[Description("刷CD")]
	CdUsage = 8,
	[Description("推拉位移")]
	Movement = 9,
	[Description("生成召唤物")]
	Summon = 10,
	[Description("移除召唤物")]
	SunmmonRemove = 11,
	[Description("召唤法术场")]
	MagicField = 12,
	[Description("主动自身传送")]
	SelfTransmit = 13,
	[Description("主动非自身传送")]
	MassTransmit = 14,
	[Description("冲锋")]
	Charge = 15,
	[Description("召唤掩体")]
	SummonCover = 16,
	[Description("再动")]
	ExAction = 17,
	[Description("buff的效果转移")]
	BuffTransmit = 18,
	[Description("随机buff")]
	RandomBuff = 19,
	[Description("法术场清除")]
	MagicFieldClear = 20,
	[Description("扣除buff护盾")]
	RemoveBuffShield = 21,
	[Description("幻像")]
	Mirage = 22,
	[Description("属性变化值转化为buff层数")]
	TriggerVar2Buff = 23,
	[Description("获取通过养变动ID的buff")]
	GetGroupBuff = 24,
	[Description("引用子结构技能")]
	PartCastSkill = 25,
	[Description("翻滚（不受阻挡的冲锋）")]
	Roll = 26,
	[Description("产生buff(新lifetime)")]
	BuffNewLifetime = 27,
	[Description("生成关卡交互物")]
	Interaction = 28,
	[Description("转向(Buff用)")]
	Rotate = 29,
	[Description("主动自身传送")]
	TransmitWithTarget = 30,
	[Description("额外获得1层buff")]
	BuffOnceMore = 31,
	[Description("对目标进行1次普攻")]
	NormalAttack = 32,
	[Description("伤害偏转")]
	DamageDeflection = 33,
	[Description("属性寄存")]
	NumberStorage = 34,
	[Description("扣除指定属性值")]
	DeductProperty = 35,
	[Description("掩体耐久修复")]
	CoverHpRestore = 36,
	[Description("结算目标身上BuffResult")]
	HandleTargetBuffResult = 37,
	[Description("能量调整")]
	EnergyAdjustment = 38,
	[Description("召唤傀儡施法")]
	DummyCastSkill = 39,
	[Description("增益buff的持续时间叠加")]
	AdditiveBuffLifetime = 40,
	[Description("秒杀索敌单位")]
	KillTarget = 41,
	[Description("技能后对索敌释放同技能")]
	SkillAfterToOtherSameSkill = 42,
	[Description("执行单位级别的回溯")]
	RewindForSingleObject = 43,
	[Description("传送他人")]
	TeleportOther = 44,
	[Description("添加Tag")]
	AddTag = 46,
	[Description("驱散Tag")]
	DispelTag = 47,
	[Description("拉人上车")]
	Aboard = 48,
	[Description("刷新buff公式")]
	RefreshBuffFormula = 49,
	[Description("特殊回血")]
	SpecialRecovery = 50,
	[Description("特殊能量恢复")]
	SpecialEnergyRecover = 51,
	[Description("普攻齐射")]
	Salvo = 52,
	[Description("Result集合")]
	BatchResult = 100,
	[Description("属性变化")]
	PropModify = 101,
	[Description("buff特性")]
	Feature = 102,
	[Description("技能禁用")]
	Forbidden = 103,
	[Description("免疫伤害")]
	ImmunityHurt = 104,
	[Description("免疫buff")]
	ImmunityBuff = 105,
	[Description("护盾")]
	Shield = 106,
	[Description("施加光环")]
	Aura = 107,
	[Description("修改阵营")]
	StageChange = 108,
	[Description("实体变化")]
	EntityChange = 109,
	[Description("指定技能射程变更")]
	RangeChange = 110,
	[Description("掩体转换")]
	CoverMutate = 111,
	[Description("弱元素标记")]
	WeakElementTag = 112,
	[Description("法术场专用光环")]
	MagicFieldAura = 113,
	[Description("修改技能元素类型和伤害类型")]
	ChangeElement = 114,
	[Description("导染的额外消耗")]
	PotentialAdditionalCost = 115,
	[Description("属性变化，仅在当前buff出生或消亡时刷新")]
	PropModifyOnce = 116,
	[Description("弱武器标记")]
	WeakWeaponTag = 117,
	[Description("受到伤害上限")]
	MaxHurt = 118,
	[Description("免疫法术场")]
	ImmunityMagicField = 119,
	[Description("免疫伤害(可以发消息)")]
	NewImmunityHurt = 120,
	[Description("无视稳态")]
	ImmunitySuppress = 121,
	[Description("分摊/寄存伤害")]
	DivideDamage = 122,
	[Description("属性动态限制范围")]
	DynamicAttrLimitation = 123,
	[Description("修改技能使用次数")]
	ModifyAbilityCastCount = 124,
	[Description("分摊伤害")]
	SpreadDamage = 126,
	[Description("负数防御增伤")]
	NegativeDefenseDamage = 127,
	[Description("区域单位数量检测")]
	RangeCheckEntityCount = 128,
	[Description("保护周围掩体")]
	ProtectAroundCover = 129,
	[Description("只使用指定技能list")]
	SpecifyUseOnlySkills = 130,
	[Description("buff出生替换")]
	ApplyBuffReplace = 131,
	[Description("与施法者伤害关系(相对伤害属性)")]
	RelativeDamageAttributes = 132,
	[Description("替代指定buff被驱散")]
	InsteadOfBuffDispel = 133,
	[Description("与施法者免疫关系(相对伤害免疫)")]
	RelativeDamageImmunity = 134,
	[Description("平摊治疗")]
	SpreadHeal = 135,
	[Description("随机弱点")]
	RandomWeakness = 136,
	[Description("克制伤害变化")]
	RestrainOrDmgChange = 137,
	[Description("造成的线性位移变化")]
	DisplacementChange = 138,
	[Description("免疫负面地格")]
	OnImmunityNegativeMagicField = 139,
	[Description("添加动态属性")]
	AddDymAttr = 140,
	[Description("策反效果")]
	Betray = 141,
	[Description("能量获取变化")]
	EnergyBounce = 142,
	[Description("伤害前特殊属性加成")]
	PreDamagePropModify = 45,
	[Description("添加特殊单位标记")]
	ObjTypeSign = 143,
	[Description("支援技能射程拓展")]
	SupportSkillRangeExtension = 144,
	[Description("属性无效化")]
	AttributeInvalidate = 145,
	[Description("修改枪械Tag")]
	ModifyWeaponTag = 146,
	[Description("延迟稳态崩溃恢复")]
	DelaySuppressRecover = 148,
	[Description("增加额外敌方战斗类型")]
	AddEnemyBattleType = 149,
	[Description("禁止离开法术场功能")]
	StayStageCell = 150,
	[Description("指定buff属性变化提升")]
	BuffPropertyImprove = 151,
	[Description("掩体破坏")]
	CoverDestroy = 10000
}
