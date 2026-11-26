using Lens.Framework.UI;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur.WorldHud;
using TMPro;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudFunctionTypeComponent : HudSubBaseComponent
{
	public LImage functionTypeImage;

	public TextMeshProUGUI functionTitleText;

	private const string m_defaultPath = "UI/Icon/BSHud/tex_world_icon_npc_shop.png";

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		FillText();
		_RefreshIcon();
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
		FillText();
	}

	private void FillText()
	{
		if (m_View.DataHandler.HudConfig != null)
		{
			functionTitleText.text = m_View.DataHandler.HudConfig.text.value;
		}
		else if (m_UserToken != null)
		{
			NPCFuncToken nPCFuncToken = (NPCFuncToken)m_UserToken;
			functionTitleText.text = nPCFuncToken.functionTitle;
		}
	}

	private void _RefreshIcon()
	{
		if (m_View.DataHandler.HudConfig != null && !string.IsNullOrEmpty(m_View.DataHandler.HudConfig.imagePath))
		{
			functionTypeImage.LoadSprite(m_View.DataHandler.HudConfig.imagePath);
		}
		else
		{
			functionTypeImage.LoadSprite("UI/Icon/BSHud/tex_world_icon_npc_shop.png");
		}
	}
}
