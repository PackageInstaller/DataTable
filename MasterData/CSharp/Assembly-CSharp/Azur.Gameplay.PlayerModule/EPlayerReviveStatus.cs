using System.ComponentModel;

namespace Azur.Gameplay.PlayerModule;

public enum EPlayerReviveStatus
{
	[Description("不在复活中")]
	None,
	[Description("正在死亡")]
	Dying,
	[Description("死亡")]
	Dead,
	[Description("等待战斗状态")]
	WaitBattle,
	[Description("发起复活请求")]
	ReqReviveNet,
	[Description("传送")]
	Transfer,
	[Description("切人中")]
	SwitchHero
}
