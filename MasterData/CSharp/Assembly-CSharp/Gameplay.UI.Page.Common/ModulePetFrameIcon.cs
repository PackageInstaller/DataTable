using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Gameplay.UI.Page.Common;

public class ModulePetFrameIcon : UILuaModule
{
	private const string MODULE_PET_FLASH_EFT = "modulePetFlashEft";

	private const string ACTIVE_SELF = "activeSelf";

	private UIBindingBinderWrap<ModulePetFlashEft> m_modulePetFlashEft;

	private GameObjectBinderWrapBool m_activeSelf;

	private const string IMG_ICON = "img_icon";

	private const string RECT_IMG_ICON = "rect_img_icon";

	private LFrameAnimSpriteImage m_imgIcon;

	private RectTransform m_rectImgIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = bind.GetComponent<LFrameAnimSpriteImage>("img_icon");
		m_rectImgIcon = bind.GetComponent<RectTransform>("rect_img_icon");
		m_modulePetFlashEft = new UIBindingBinderWrap<ModulePetFlashEft>("modulePetFlashEft", bind, this);
		m_activeSelf = new GameObjectBinderWrapBool("activeSelf", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePetFlashEft.Dispose();
	}

	public override void SetUiName()
	{
		uiName = "modulePetFrameIcon";
	}

	public void SetGuid(ulong guid, bool autoPlay)
	{
		scriptObject.DoAction("setGuid", guid, autoPlay, LuaCallMode.Self);
	}

	public void SetColor(Color color)
	{
		scriptObject.DoAction("SetColor", color);
	}
}
