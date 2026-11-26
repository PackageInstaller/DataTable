using System;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Common;

public class ModuleButtonMall : UIModule
{
	protected const string IMG_ITEM = "img_item";

	protected const string TXT_NUM = "txt_num";

	protected const string TXT_LINE_NUM = "txt_lineNum";

	protected const string ON_CLICK = "onClick";

	protected const string ACTIVE_LINE_NUM = "active_lineNum";

	protected const string ACTIVE_ITEM_ICON = "active_itemIcon";

	protected const string TXT_RIGHT_PART = "txt_rightPart";

	protected const string ACTIVE_RIGHT_PART = "active_rightPart";

	protected const string ACTIVE_LEFTPART = "active_leftpart";

	protected LImageBinderWrap<string> m_imgItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLineNum;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeLineNum;

	protected GameObjectBinderWrapBool m_activeItemIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRightPart;

	protected GameObjectBinderWrapBool m_activeRightPart;

	protected GameObjectBinderWrapBool m_activeLeftpart;

	private Action m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_txtLineNum = new LTextMeshProUGUIBinderWrap<string>("txt_lineNum", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeLineNum = new GameObjectBinderWrapBool("active_lineNum", bind);
		m_activeItemIcon = new GameObjectBinderWrapBool("active_itemIcon", bind);
		m_txtRightPart = new LTextMeshProUGUIBinderWrap<string>("txt_rightPart", bind);
		m_activeRightPart = new GameObjectBinderWrapBool("active_rightPart", bind);
		m_activeLeftpart = new GameObjectBinderWrapBool("active_leftpart", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	private void OnClick()
	{
		m_callback?.Invoke();
	}

	public void SetData(Action callback, ModuleButtonMallParams btnParams)
	{
		m_callback = callback;
		RewardData data = new RewardData
		{
			itemId = btnParams.itemId,
			itemType = btnParams.itemType
		};
		if (btnParams.isPurchase || data.itemId == 0 || data.itemType == 0)
		{
			m_activeItemIcon.Value = false;
		}
		else
		{
			m_activeItemIcon.Value = true;
			string rewardIcon = RewardUtil.GetRewardIcon(data);
			m_imgItem.Value = rewardIcon;
		}
		m_activeLeftpart.Value = !string.IsNullOrEmpty(btnParams.txtNum);
		if (!btnParams.isPurchase && !string.IsNullOrEmpty(btnParams.txtNum))
		{
			m_txtNum.Value = DataNumUtil.GetNumString(btnParams.txtNum.ToInt());
		}
		else
		{
			m_txtNum.Value = btnParams.txtNum;
		}
		m_txtLineNum.Value = btnParams.txtLineNum;
		m_activeLineNum.Value = btnParams.txtLineNum.Length > 0;
		m_activeRightPart.Value = !string.IsNullOrEmpty(btnParams.txtRightTxt);
		m_txtRightPart.Value = btnParams.txtRightTxt;
		if (!btnParams.isPurchase && LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", btnParams.itemType, btnParams.itemId) < btnParams.txtNum.ToInt())
		{
			m_txtNum.Value = "<color=#FF5E63>" + DataNumUtil.GetNumString(btnParams.txtNum.ToInt()) + "</color>";
		}
	}
}
