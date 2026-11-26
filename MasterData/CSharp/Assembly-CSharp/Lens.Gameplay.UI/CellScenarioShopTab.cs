using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioShopTab : UIModule
{
	protected const string TXT_NAME_UN = "txt_NameUn";

	protected const string TAB_ID = "tab_id";

	protected const string TXT_NAME_SEL = "txt_NameSel";

	protected const string IMG_ICON_UN = "img_iconUn";

	protected const string IMG_ICON_SEL = "img_iconSel";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameUn;

	protected LTabItemBinderWrapInt m_tabId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameSel;

	protected LImageBinderWrap<string> m_imgIconUn;

	protected LImageBinderWrap<string> m_imgIconSel;

	protected const string RECT_REDDOT = "rectReddot";

	protected RectTransform m_rectReddot;

	private int m_shopType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectReddot = bind.GetComponent<RectTransform>("rectReddot");
		m_txtNameUn = new LTextMeshProUGUIBinderWrap<string>("txt_NameUn", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
		m_txtNameSel = new LTextMeshProUGUIBinderWrap<string>("txt_NameSel", bind);
		m_imgIconUn = new LImageBinderWrap<string>("img_iconUn", bind);
		m_imgIconSel = new LImageBinderWrap<string>("img_iconSel", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int shopTypeId, bool isReload)
	{
		m_shopType = shopTypeId;
		m_tabId.Value = shopTypeId;
		TDGameEventsCulShoptype data = TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetData(m_shopType);
		if (data != null)
		{
			m_txtNameUn.Value = data.name.value;
			m_txtNameSel.Value = data.name.value;
			string value = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : "");
			m_imgIconUn.Value = value;
			m_imgIconSel.Value = value;
		}
		else
		{
			m_txtNameUn.Value = string.Empty;
			m_txtNameSel.Value = string.Empty;
			m_imgIconUn.Value = "";
			m_imgIconSel.Value = "";
		}
		m_rectReddot.gameObject.SetActive(value: false);
	}
}
