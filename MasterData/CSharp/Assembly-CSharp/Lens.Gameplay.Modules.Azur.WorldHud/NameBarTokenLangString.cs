using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class NameBarTokenLangString : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public FormatLangString text;

	public string col;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		col = null;
		if (text != null)
		{
			FormatLangString.Free(text);
			text = null;
		}
	}
}
