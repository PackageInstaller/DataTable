using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGetDormFashion")]
public class PageGetDormFashion : Page
{
	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string IMG_FASHION_ICON = "img_fashion_icon";

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LImageBinderWrap<string> m_imgFashionIcon;

	private int m_itemId;

	private int m_itemType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_imgFashionIcon = new LImageBinderWrap<string>("img_fashion_icon", bind);
	}

	public override void Created()
	{
		m_onClickClose.Add = OnBtnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is CommonUIOptions<int, int> commonUIOptions)
		{
			m_itemId = commonUIOptions.value1;
			m_itemType = commonUIOptions.value2;
		}
		Refresh();
	}

	private void Refresh()
	{
		_ = m_itemType;
		_ = m_itemId;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_itemType, m_itemId);
		m_imgFashionIcon.Value = itemConfig.icon;
	}

	private void OnBtnClickClose()
	{
		UIManager.Close(name);
	}
}
