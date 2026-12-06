using System.ComponentModel;

public enum IIBPDPNAAOP
{
	[Description("0表示监听任意变化")]
	Any,
	[Description("1表示监听增长")]
	Increase,
	[Description("2表示监听减少（可能后续这里存在对增长单位的倍数监听）")]
	Decrease
}
