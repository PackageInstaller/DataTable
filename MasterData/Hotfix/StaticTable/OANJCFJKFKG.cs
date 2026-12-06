using System.ComponentModel;

public enum OANJCFJKFKG
{
	Unknown,
	[Description("将技能目标的buff转移给施法者")]
	FromTarget2Releaser,
	[Description("将施法者的buff转移给目标")]
	FromReleaser2Target,
	[Description("将Owner的buff转移给目标")]
	OwnerBuff2Target,
	[Description("将目标的buff转移给buff的owner")]
	TargetBuffToOwner
}
