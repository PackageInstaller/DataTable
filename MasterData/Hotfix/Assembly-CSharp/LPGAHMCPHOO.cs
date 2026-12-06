using System.ComponentModel;

public enum LPGAHMCPHOO
{
	[Description("单击")]
	Click = 1,
	[Description("长按")]
	LongPress,
	[Description("连点")]
	ContinuousClick,
	[Description("拖动")]
	Slide
}
