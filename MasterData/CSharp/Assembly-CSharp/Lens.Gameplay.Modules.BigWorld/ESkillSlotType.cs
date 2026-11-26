using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESkillSlotType
{
	None = 0,
	[Description("普通攻击")]
	Attack = 1,
	[Description("重击")]
	Skill1 = 2,
	[Description("技能")]
	Skill2 = 3,
	[Description("大招")]
	UltraSkill = 4,
	[Description("宠物技能指挥")]
	CommandPetUltra = 5,
	CoopSkill = 11,
	AI_LEGAL_SLOT_RANGE = 100,
	[Description("前闪")]
	Evade = 101,
	[Description("后闪")]
	EvadeBack = 102,
	[Description("跳跃")]
	Jump = 114,
	[Description("二段跳")]
	DoubleJump = 115,
	[Description("留场技能")]
	ExitSkill = 201,
	[Description("入场动作")]
	EnterDash = 202,
	[Description("入场技能")]
	EnterSkill = 203,
	[Description("闪A")]
	EvadeAttack = 204,
	[Description("宠物大招闪现")]
	PetUltraBlink = 205,
	[Description("宠物大招")]
	PetUltra = 206,
	[Description("极限反击")]
	EvadeBoostAttack = 207,
	[Description("角色用合击技能")]
	PlayerJointStrikeSkill = 208,
	[Description("反制技能")]
	Countermeasures = 209,
	[Description("下落攻击")]
	AerialAttack = 301,
	[Description("后跳")]
	JumpBack = 401,
	[Description("左侧跳")]
	JumpLeft = 402,
	[Description("右侧跳")]
	JumpRight = 403,
	[Description("宠物解密")]
	PetPuzzleSkill = 501,
	[Description("宠物解密闪现")]
	PetPuzzleBlink = 502,
	[Description("宠物沟通")]
	PetCommunicate = 504,
	[Description("宠物合击")]
	PetJointStrikeSkill = 601,
	[Description("奇波对战角色通用技能槽位1")]
	KiBoVersusCommonSkill1 = 701,
	[Description("奇波对战角色通用技能槽位2")]
	KiBoVersusCommonSkill2 = 702,
	[Description("坐骑技能")]
	MountSkill = 751,
	[Description("飞行射击")]
	FlightShootSkill = 752,
	[Description("飞行蓄力射击")]
	FlightUltimateSkill = 753,
	[Description("飞行近战")]
	FlightMeleeSkill = 754,
	[Description("飞行加速")]
	FlightBoostSkill = 755,
	[Description("飞行左翻滚")]
	FlightLeftRoll = 756,
	[Description("飞行右翻滚")]
	FlightRightRoll = 757,
	[Description("飞行上翻滚")]
	FlightUpRoll = 758,
	[Description("飞行下翻滚")]
	FlightDownRoll = 759,
	[Description("骑乘跑酷技能")]
	CoolRunningSkill = 770,
	[Description("炸弹水花技能槽位")]
	PopperPartySkill = 901
}
