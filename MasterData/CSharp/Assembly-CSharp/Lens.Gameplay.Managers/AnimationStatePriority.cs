using Lens.Gameplay.Tools;

namespace Lens.Gameplay.Managers;

[CsvTable("battletemp/animation_state_priority", CsvType.Normal)]
public class AnimationStatePriority
{
	[CsvColumn(1, "动画模块", "string", "C", "")]
	public string modeType;

	[CsvColumn(2, "Lod0动画大小", "string", "C", "")]
	public string lod0Size;

	[CsvColumn(3, "Lod1动画大小", "string", "C", "")]
	public string lod1Size;

	[CsvColumn(4, "Lod2动画大小", "string", "C", "")]
	public string lod2Size;

	[CsvColumn(5, "Lod3动画大小", "string", "C", "")]
	public string lod3Size;

	[CsvColumn(6, "Lod4动画大小", "string", "C", "")]
	public string lod4Size;

	[CsvColumn(7, "总计", "string", "C", "")]
	public string allSize;
}
