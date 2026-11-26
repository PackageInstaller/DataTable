using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public enum PartyStateType
{
	None,
	[Description("泡泡")]
	Bubble,
	[Description("墨渍")]
	Blot,
	[Description("隐身")]
	Hiding,
	[Description("冲锋变身")]
	ChargeHenShin,
	[Description("防御罩")]
	Shield,
	[Description("加速")]
	Accelerate,
	[Description("地刺变身")]
	ThornHenShin,
	[Description("减速")]
	Decelerate,
	[Description("撼地变身")]
	DizzinessHenShin,
	[Description("撼地")]
	Dizziness,
	[Description("踩香蕉")]
	SteppingOnBanana,
	[Description("风场")]
	WindSite,
	[Description("麻痹")]
	Numbness,
	[Description("击中")]
	Hit,
	[Description("巨大弹弓")]
	Bow
}
