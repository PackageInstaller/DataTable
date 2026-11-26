using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Common;

public class CellEntrustReward : UIModule
{
	private const string ACTIVE_IMG_RECEIVE = "active_img_receive";

	private const string MODULE_CELL_ICON = "module_cellIcon";

	private GameObjectBinderWrapBool m_activeImgReceive;

	private UIBindingBinderWrap<CellBasicItem> m_moduleCellIcon;

	private const string M_CONTENT = "m_content";

	private RectTransform m_mContent;

	private static readonly Color s_receivedIconColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	private static readonly Color s_normalIconColor = Color.white;

	private UIDarkenSafeHelper m_darkenSafeHelper;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mContent = bind.GetComponent<RectTransform>("m_content");
		m_activeImgReceive = new GameObjectBinderWrapBool("active_img_receive", bind);
		m_moduleCellIcon = new UIBindingBinderWrap<CellBasicItem>("module_cellIcon", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleCellIcon.Dispose();
	}

	public override void Created()
	{
		m_darkenSafeHelper = ((m_mContent != null) ? m_mContent.GetComponent<UIDarkenSafeHelper>() : null);
	}

	public void SetDataContent(CellEntrustRewardData data, int index)
	{
		if (data.itemType <= 0 || data.itemId <= 0)
		{
			m_moduleCellIcon.Value?.SetContentActive(active: false);
		}
		else
		{
			m_moduleCellIcon.Value?.SetDataContent(new CellBasicItemParams
			{
				itemType = data.itemType,
				itemId = data.itemId,
				itemNum = ((data.num > 0) ? data.num : data.itemNum),
				noReddot = true,
				qualityLineActive = true
			}, index);
		}
		RefreshReceivedState(data.received);
	}

	public void setDataContent(CellEntrustRewardData data, int index)
	{
		SetDataContent(data, index);
	}

	private void RefreshReceivedState(bool received)
	{
		m_activeImgReceive.Value = received;
		if (received)
		{
			m_darkenSafeHelper?.SetGrayForLua(0.42f);
			m_moduleCellIcon.Value?.SetMainIconColor(s_receivedIconColor);
		}
		else
		{
			m_darkenSafeHelper?.ResetColors();
			m_moduleCellIcon.Value?.SetMainIconColor(s_normalIconColor);
		}
	}
}
