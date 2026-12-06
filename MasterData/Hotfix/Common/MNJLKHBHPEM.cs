using System;
using System.ComponentModel;

[Flags]
public enum MNJLKHBHPEM
{
	AllGood = 0,
	[Description("致命错误，来源未知，无法继续战斗")]
	FatalError = 1
}
