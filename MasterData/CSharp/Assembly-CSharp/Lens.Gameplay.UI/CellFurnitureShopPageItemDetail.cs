using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopPageItemDetail : UIModule
{
	protected const string TXT_ITEM_NAME = "txt_item_name";

	protected const string TXT_TAG = "txt_tag";

	protected const string TXT_DESC = "txt_desc";

	protected const string IMG_NEXT_BG = "img_next_bg";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_CONTENT = "active_content";

	protected const string ACTIVE_TAG = "active_tag";

	protected const string IMG_PRE_BG = "img_pre_bg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LImageBinderWrap<string> m_imgNextBg;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeContent;

	protected GameObjectBinderWrapBool m_activeTag;

	protected LImageBinderWrap<string> m_imgPreBg;

	protected const string ANIM = "anim";

	protected const string BG_RECT = "bg_rect";

	protected Animation m_anim;

	protected RectTransform m_bgRect;

	private TDMallShopHostel m_fromTDShopHostel;

	private TDMallShopHostel m_nextTDShopHostel;

	private const int MAIN_PAGE = 1;

	private bool m_isPaySwitch;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_bgRect = bind.GetComponent<RectTransform>("bg_rect");
		m_txtItemName = new LTextMeshProUGUIBinderWrap<string>("txt_item_name", bind);
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_imgNextBg = new LImageBinderWrap<string>("img_next_bg", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeContent = new GameObjectBinderWrapBool("active_content", bind);
		m_activeTag = new GameObjectBinderWrapBool("active_tag", bind);
		m_imgPreBg = new LImageBinderWrap<string>("img_pre_bg", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetCellData(TDMallShopHostel fromData, TDMallShopHostel nextData, bool isPaySwitch = false)
	{
		m_fromTDShopHostel = fromData;
		m_nextTDShopHostel = nextData;
		m_isPaySwitch = isPaySwitch;
		Refresh();
	}

	private void Refresh()
	{
		if (m_nextTDShopHostel == null || m_nextTDShopHostel.type == 1)
		{
			RefreshEmpty();
		}
		else
		{
			RefreshContent();
		}
	}

	private void RefreshContent()
	{
		SetEmptyStatus(m_isPaySwitch);
		RefreshBg();
		PlayShowAnim();
		if (m_isPaySwitch)
		{
			NewOrResetTimer("TimerDealRefreshContent", (float go) =>
			{
				SetEmptyStatus(isEmpty: false);
				RefreshContentDetail();
			}, 0.2f);
		}
		else
		{
			RefreshContentDetail();
		}
	}

	private void RefreshBg()
	{
		SetBg(m_nextTDShopHostel, m_imgNextBg);
		SetBg(m_fromTDShopHostel, m_imgPreBg);
	}

	private void SetBg(TDMallShopHostel data, LImageBinderWrap<string> bg)
	{
		string value = string.Empty;
		if (data != null && data.bgpic != null && data.bgpic.Length != 0)
		{
			value = data.bgpic[0];
		}
		bg.Value = value;
	}

	private void RefreshContentDetail()
	{
		if (bind != null)
		{
			string value = m_nextTDShopHostel.tag.ToString();
			m_txtItemName.Value = m_nextTDShopHostel.name.ToString();
			m_txtDesc.Value = m_nextTDShopHostel.desc.ToString();
			m_txtTag.Value = value;
			m_activeTag.Value = !string.IsNullOrEmpty(value);
		}
	}

	private void RefreshEmpty()
	{
		RefreshBg();
		SetEmptyStatus(isEmpty: true);
		PlayShowAnim();
	}

	private void SetEmptyStatus(bool isEmpty)
	{
		if (bind != null)
		{
			m_activeEmpty.Value = isEmpty;
			m_activeContent.Value = !isEmpty;
		}
	}

	private void PlayShowAnim()
	{
		if (m_isPaySwitch)
		{
			m_anim.Stop();
			m_anim.Play("anim_furnitureshopN_cell_change");
		}
	}
}
