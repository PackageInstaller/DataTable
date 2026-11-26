using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public enum EBattlePropertyExtendType
{
	[Description("当前血量")]
	HP = 10000,
	[Description("当前血量百分比")]
	PER_HP = 10002
}
