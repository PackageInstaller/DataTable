using Lens.Framework;
using Lens.Framework.UI;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class BubbleMsgToken : WorldHudDefine.IUserTokenData, IClass
{
	public FormatLangString text { get; set; }

	public string backgroundPath { get; set; }

	public string iconPath { get; set; }

	public float duration { get; set; }

	public bool forceReplace { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		if (text != null)
		{
			FormatLangString.Free(text);
			text = null;
		}
	}
}
