using System.ComponentModel;

public enum JGGBOKONKPC
{
	[Description("没有警戒")]
	None = -1,
	[Description("基础值")]
	Base,
	[Description("外部警戒，范围不跟随自身的范围")]
	External
}
