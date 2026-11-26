using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EItemEntityType
{
	[Name("普通", 0)]
	Normal,
	[Name("通用技能物件", 0)]
	SkillCast,
	[Name("米莎能量球", 0)]
	MishaRecoverBall,
	[Name("涂山芷霜_小技能幻象", 0)]
	ShadowGhost,
	[Name("跟随物件", 0)]
	FollowedItem,
	[Name("兰香子棺材", 0)]
	CoffinItem,
	[Name("Boss兰香子棺材", 0)]
	BossCoffinItem,
	[Name("Boss兰香子符咒", 0)]
	TalismanPaperItem,
	[Name("Boss兰香子墓碑", 0)]
	GraveStoneItem,
	[Name("阿玛尓蒂亚水球", 0)]
	BossCapricornItem,
	[Name("炮台召唤物", 0)]
	CannonItem,
	[Name("西芙莉雅小精灵", 0)]
	ElfItem,
	[Name("寒冰羽毛", 0)]
	IceFeatherItem,
	[Name("龙卷风召唤物", 0)]
	TornadoItem
}
