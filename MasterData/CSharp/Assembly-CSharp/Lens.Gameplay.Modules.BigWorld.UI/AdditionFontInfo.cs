using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class AdditionFontInfo
{
	public int fontSize = 20;

	public float fontSpaceX;

	public float sdfFontWidth = 0.5f;

	public float sdfInterval = 0.015f;

	public bool sdfFontItalic;

	public MyColor sdfOutLineColor = new MyColor(0f, 0f, 0f, 1f);

	public float sdfOutLineWidth = 0.1f;

	public MyColor sdfFontColorTop = new MyColor(1f, 1f, 1f, 1f);

	public MyColor sdfFontColorBot = new MyColor(0.8f, 0.8f, 0.8f, 1f);

	public MyColor sdfGlowColor = new MyColor(1f, 1f, 1f, 1f);

	public float sdfGlowWidth = 1f;

	public float sdfGlowBlur;

	public float cowY;
}
