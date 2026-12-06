using System.ComponentModel;

public enum OLCOOAIMEIK
{
	[Description("普通伤害")]
	Normal,
	[Description("特效伤害")]
	Fx,
	[Description("真实伤害")]
	Real,
	[Description("免疫伤害")]
	Immunity,
	[Description("暴击伤害")]
	Critical,
	[Description("治疗")]
	Health
}
