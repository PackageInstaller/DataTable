using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Gameplay.UI.Page.Common;

public class ModulePetFlashEft : UILuaModule
{
	private const string ACTIVE_SPECIAL_EFT = "active_specialEft";

	private GameObjectBinderWrapBool m_activeSpecialEft;

	private const string IMG_SPECIAL_EFT = "imgSpecialEft";

	private LFrameAnimSpriteImage m_imgSpecialEft;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgSpecialEft = bind.GetComponent<LFrameAnimSpriteImage>("imgSpecialEft");
		m_activeSpecialEft = new GameObjectBinderWrapBool("active_specialEft", bind);
	}

	public override void SetUiName()
	{
		uiName = "modulePetFlashEft";
	}
}
