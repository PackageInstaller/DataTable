using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Common;

public class ModuleCommonBtn : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string ON_CLICK = "onClick";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_COST = "txt_cost";

	protected const string ACTIVE_COST = "active_cost";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected GameObjectBinderWrapBool m_activeCost;

	private ModuleCommonBtnParams m_params = new ModuleCommonBtnParams();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeCost = new GameObjectBinderWrapBool("active_cost", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public override void Destroy()
	{
		m_onClick.Remove = OnClick;
		base.Destroy();
	}

	public void SetData(ModuleCommonBtnParams param)
	{
		m_params = param ?? new ModuleCommonBtnParams();
		m_txtName.Value = m_params.txtName ?? string.Empty;
		RefreshCostArea();
	}

	public void SetAnimState(string state)
	{
	}

	private void OnClick()
	{
		m_params?.callback?.Invoke();
	}

	private void RefreshCostArea()
	{
		ModuleCommonBtnParams moduleCommonBtnParams = m_params;
		bool flag = moduleCommonBtnParams != null && moduleCommonBtnParams.itemType.HasValue && m_params.itemType.Value != 0;
		m_activeCost.Value = flag;
		if (!flag)
		{
			return;
		}
		int value = m_params.itemType.Value;
		int valueOrDefault = m_params.itemId.GetValueOrDefault();
		RefreshCostIcon(value, valueOrDefault);
		string text = m_params.itemNumTxt ?? string.Empty;
		if (m_params.itemNum.HasValue)
		{
			int value2 = m_params.itemNum.Value;
			text = value2.ToString();
			if (TryGetOwnItemNum(value, valueOrDefault, out var ownNum) && ownNum < value2)
			{
				text = GameUtil.FillColor(text, "#FFA6A6");
			}
		}
		m_txtCost.Value = text;
	}

	private void RefreshCostIcon(int itemType, int itemId)
	{
		ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getItemConfig(itemType, itemId);
		string value = ((!string.IsNullOrEmpty(itemConfigData?.icon_small)) ? itemConfigData.icon_small : itemConfigData?.icon);
		if (!string.IsNullOrEmpty(value))
		{
			m_imgIcon.Value = value;
		}
	}

	private static bool TryGetOwnItemNum(int itemType, int itemId, out long ownNum)
	{
		switch ((DataConst.ResType)itemType)
		{
		case DataConst.ResType.currency:
		case DataConst.ResType.reputation:
			ownNum = (AzurWorld.playerMgr?.myPlayerData?.GetCurrencyNum(itemId)).GetValueOrDefault();
			return true;
		case DataConst.ResType.commonItem:
			ownNum = AzurWorld.BagMgr?.getItemNumByItemId(itemId) ?? 0;
			return true;
		default:
			ownNum = 0L;
			return false;
		}
	}
}
