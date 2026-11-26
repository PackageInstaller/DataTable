using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public struct TextColor
{
	public MyColor colorTop;

	public MyColor colorBot;

	public static TextColor defaultColor = new TextColor
	{
		colorTop = new MyColor(1f, 1f, 1f, 1f),
		colorBot = new MyColor(1f, 1f, 1f, 1f)
	};
}
