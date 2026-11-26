using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellAbbysRewardItem : UIModule
{
	private const string ACTIVE_IMG_RECEIVE = "active_img_receive";

	private const string COLOR_ICON = "color_icon";

	private GameObjectBinderWrapBool m_activeImgReceive;

	private LImageBinderWrapColor m_colorIcon;

	private const string M_CONTENT = "m_content";

	public const string MODULE_CELLICONBGRECT = "module_cellIconBag";

	private RectTransform m_content;

	private RectTransform m_module_cellIconBagRect;

	private CellIconBag m_moduleCellIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeImgReceive = new GameObjectBinderWrapBool("active_img_receive", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_content = bind.GetComponent<RectTransform>("m_content");
		m_module_cellIconBagRect = bind.GetComponent<RectTransform>("module_cellIconBag");
		m_moduleCellIcon = AddModule<CellIconBag, GameObject>(this, m_module_cellIconBagRect.gameObject);
	}

	public override void Created()
	{
	}

	public void Refresh(AbbysLevelRewardItemData data)
	{
		int itemType = data.itemType;
		int itemId = data.itemId;
		int num = data.num;
		bool received = data.received;
		if (itemType == -1)
		{
			m_moduleCellIcon.SetContentActive(active: false);
		}
		else
		{
			m_moduleCellIcon.SetGeneralContent(itemType, itemId, num);
		}
		m_activeImgReceive.Value = received;
		if (!received)
		{
			return;
		}
		UIDarkenSafeHelper component = m_content.GetComponent<UIDarkenSafeHelper>();
		if (component != null)
		{
			if (received)
			{
				component.SetGrayForLua(0.42f);
				ColorUtility.TryParseHtmlString("#808080", out var color);
				m_colorIcon.Value = color;
			}
			else
			{
				component.ResetColors();
				ColorUtility.TryParseHtmlString("#FFFFFF", out var color2);
				m_colorIcon.Value = color2;
			}
		}
	}
}
