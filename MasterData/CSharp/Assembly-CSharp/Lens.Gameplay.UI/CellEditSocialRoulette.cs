using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellEditSocialRoulette : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string GO_SELECT_BG = "go_selectBg";

	private const string ON_CLICK_SELECT = "onClick_select";

	private const string TXT_NAME = "txt_name";

	private const string GO_CONTENT = "go_content";

	private const string GO_EQUIPED = "go_equiped";

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_goSelectBg;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_goContent;

	private GameObjectBinderWrapBool m_goEquiped;

	private const string BTN_CLICK_BG = "clickBG";

	private RectTransform m_btnClickBG;

	private uint id;

	private int type;

	public uint ID => id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClickBG = bind.GetComponent<RectTransform>("clickBG");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goSelectBg = new GameObjectBinderWrapBool("go_selectBg", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goEquiped = new GameObjectBinderWrapBool("go_equiped", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		m_onClickSelect.Remove = ClickSelected;
	}

	public void InitCell(bool isInit, uint _id)
	{
		if (_id == 0)
		{
			m_goContent.Value = false;
			return;
		}
		m_goContent.Value = true;
		id = _id;
		UpdateEquip();
		RefreshBagEditData();
		if (isInit)
		{
			m_onClickSelect.Remove = ClickSelected;
			m_onClickSelect.Add = ClickSelected;
		}
	}

	public void UpdateEquip()
	{
		m_goEquiped.Value = StoreManager.GetStore<SocialRouletteStore>().IsOnSocialRouletteWheelById(id);
	}

	private void RefreshBagEditData()
	{
		if (id != 0)
		{
			TDSocialWheel data = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData((int)id);
			type = data.type;
			m_txtName.Value = data.name.value;
			if (data.icon != null && data.icon.Length != 0)
			{
				m_imgIcon.Value = data.icon[0];
			}
		}
		else
		{
			m_goContent.Value = false;
		}
	}

	private void ClickSelected()
	{
		SocialRouletteArgs socialRouletteArgs = ClassManager.Get<SocialRouletteArgs>();
		socialRouletteArgs.id = id;
		socialRouletteArgs.type = type;
		Emit(ESocialRoulette.ClickEquip, (BaseModuleEventArgs)socialRouletteArgs);
	}

	public GameObject getRaycastGo()
	{
		if (m_btnClickBG != null)
		{
			return m_btnClickBG.gameObject;
		}
		return null;
	}
}
