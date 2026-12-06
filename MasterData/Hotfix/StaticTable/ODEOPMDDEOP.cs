using System.ComponentModel;

public enum ODEOPMDDEOP
{
	[Description("目标格连线上的掩体")]
	LineCover,
	[Description("爆破类型")]
	Explosion,
	[Description("无视掩体")]
	IgnoreCover,
	[Description("爆破但忽略角色减伤")]
	ExplosionButIgnoreRole,
	[Description("正常射击但忽略角色减伤")]
	LineCoverButIgnoreRole
}
