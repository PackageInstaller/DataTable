using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellIconLibraryBook : UIModule
{
	protected const string TFM_UNLOCK = "tfmUnlock";

	protected const string TFM_SELECTED = "tfmSelected";

	protected const string TXT_DESC = "txtDesc";

	protected const string TFM_REDDOW_NEW = "tfmReddowNew";

	protected const string IMG_BOOK = "imgBook";

	protected const string ON_CLICK = "onClick";

	protected const string TXT_COLLECT = "txtCollect";

	protected const string ACTIVE_SHOW = "active_show";

	protected const string TXT_UN_COLLECT = "txtUnCollect";

	protected const string ACTIVE_C = "active_c";

	protected const string ACTIVE_UN_C = "active_unC";

	protected const string COLOR_BG_BUTTON = "color_BgButton";

	protected const string COLOR_IMG_BOOK = "color_imgBook";

	protected const string COLOR_TXT_DESC = "color_txtDesc";

	protected GameObjectBinderWrapBool m_tfmUnlock;

	protected GameObjectBinderWrapBool m_tfmSelected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_tfmReddowNew;

	protected LImageBinderWrap<string> m_imgBook;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCollect;

	protected GameObjectBinderWrapBool m_activeShow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnCollect;

	protected GameObjectBinderWrapBool m_activeC;

	protected GameObjectBinderWrapBool m_activeUnC;

	protected LImageBinderWrapColor m_colorBgButton;

	protected LImageBinderWrapColor m_colorImgBook;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtDesc;

	protected const string ANIM_SELECT = "anim_Select";

	protected Animation m_animSelect;

	private bool m_isEmpty;

	private int m_seriesId;

	private bool m_isSelected;

	private bool m_hasSelectedState;

	private Action<cellIconLibraryBook> m_callback;

	public int SeriesId => m_seriesId;

	public bool IsEmpty => m_isEmpty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSelect = bind.GetComponent<Animation>("anim_Select");
		m_tfmUnlock = new GameObjectBinderWrapBool("tfmUnlock", bind);
		m_tfmSelected = new GameObjectBinderWrapBool("tfmSelected", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_tfmReddowNew = new GameObjectBinderWrapBool("tfmReddowNew", bind);
		m_imgBook = new LImageBinderWrap<string>("imgBook", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_txtCollect = new LTextMeshProUGUIBinderWrap<string>("txtCollect", bind);
		m_activeShow = new GameObjectBinderWrapBool("active_show", bind);
		m_txtUnCollect = new LTextMeshProUGUIBinderWrap<string>("txtUnCollect", bind);
		m_activeC = new GameObjectBinderWrapBool("active_c", bind);
		m_activeUnC = new GameObjectBinderWrapBool("active_unC", bind);
		m_colorBgButton = new LImageBinderWrapColor("color_BgButton", bind);
		m_colorImgBook = new LImageBinderWrapColor("color_imgBook", bind);
		m_colorTxtDesc = new LTextMeshProUGUIBinderWrapColor("color_txtDesc", bind);
	}

	public override void Created()
	{
		bind.SetAction("onClick", OnClick);
	}

	public void SetData(bool isEmpty, int seriesId, Action<cellIconLibraryBook> callback)
	{
		m_isEmpty = isEmpty;
		m_seriesId = seriesId;
		m_callback = callback;
		m_hasSelectedState = false;
		RefreshView();
	}

	private void OnClick()
	{
		m_callback?.Invoke(this);
	}

	private void RefreshView()
	{
		if (m_isEmpty)
		{
			bind.SetBool("active_show", val: false);
			return;
		}
		bind.SetBool("active_show", val: true);
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (!(data == null))
		{
			bind.SetString("txtDesc", data.name?.value ?? string.Empty);
			RefreshDataChange();
			string[] icon = data.icon;
			if (icon != null && icon.Length != 0)
			{
				bind.SetString("imgBook", icon[0]);
			}
			int num = ((data.subId != null) ? data.subId.Count : 0);
			int seriesCollectedCount = LibraryBookStore.GetStore().GetSeriesCollectedCount(m_seriesId);
			string val = seriesCollectedCount + "/" + num;
			bind.SetString("txtCollect", val);
			bind.SetString("txtUnCollect", val);
			bind.SetBool("active_c", seriesCollectedCount > 0);
			bind.SetBool("active_unC", seriesCollectedCount <= 0);
		}
	}

	public void SetSelected(bool isSelected, bool playSelectedAnim)
	{
		if (!m_hasSelectedState || m_isSelected != isSelected)
		{
			m_hasSelectedState = true;
			m_isSelected = isSelected;
			bind.SetBool("tfmSelected", isSelected);
			if ((playSelectedAnim & isSelected) && m_animSelect != null)
			{
				m_animSelect.Stop();
				m_animSelect.Play();
			}
		}
	}

	public void RefreshDataChange()
	{
		if (!m_isEmpty)
		{
			LibraryBookStore store = LibraryBookStore.GetStore();
			bool flag = store.IsSeriesAnyCollected(m_seriesId);
			bool val = store.IsSeriesContainNew(m_seriesId);
			bind.SetBool("tfmReddowNew", val);
			bind.SetBool("tfmUnlock", !flag);
			ColorUtility.TryParseHtmlString(flag ? "#FFFFFF" : "#808080", out var color);
			bind.SetColor("color_BgButton", color);
			bind.SetColor("color_imgBook", color);
			bind.SetColor("color_txtDesc", color);
		}
	}
}
