using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class moduleLibraryBookInfo : UIModule
{
	protected const string TXT_BOOK_GROUP_NAME = "txtBookGroupName";

	protected const string TXT_COLLECTED = "txtCollected";

	protected const string TXT_DESC = "txtDesc";

	protected const string LIST_TAB = "listTab";

	protected const string SELECT_TAB = "selectTab";

	protected const string MODULE_LIBRARY_BOOK_TAGS = "moduleLibraryBookTags";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string UN_COLLECTED = "unCollected";

	protected const string IMG_ITEM = "img_item";

	protected const string ACTIVE_IMG = "active_img";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_LOCK_BTN = "active_lock_btn";

	protected const string ACTIVE_UNLOCK_BTN = "active_unlock_btn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBookGroupName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCollected;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_listTab;

	protected LTextMeshProUGUIBinderWrap<string> m_selectTab;

	protected LListBinderModuleWrap<cellLibraryTag> m_moduleLibraryBookTags;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected GameObjectBinderWrapBool m_unCollected;

	protected LImageBinderWrap<string> m_imgItem;

	protected GameObjectBinderWrapBool m_activeImg;

	protected GameObjectBinderWrapBool m_activeLockBtn;

	protected GameObjectBinderWrapBool m_activeUnLockBtn;

	protected GameObjectBinderWrapBool m_activeLock;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private const string OpenAnimTimer = "openAnim";

	private TimerComponent m_timerComp;

	private int m_bookGroupId;

	private bool m_collected;

	private List<int> m_categoryList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtBookGroupName = new LTextMeshProUGUIBinderWrap<string>("txtBookGroupName", bind);
		m_txtCollected = new LTextMeshProUGUIBinderWrap<string>("txtCollected", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_listTab = new LTextMeshProUGUIBinderWrap<string>("listTab", bind);
		m_selectTab = new LTextMeshProUGUIBinderWrap<string>("selectTab", bind);
		m_moduleLibraryBookTags = new LListBinderModuleWrap<cellLibraryTag>("moduleLibraryBookTags", bind, this);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_unCollected = new GameObjectBinderWrapBool("unCollected", bind);
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_activeImg = new GameObjectBinderWrapBool("active_img", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeLockBtn = new GameObjectBinderWrapBool("active_lock_btn", bind);
		m_activeUnLockBtn = new GameObjectBinderWrapBool("active_unlock_btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLibraryBookTags.Dispose();
	}

	public override void Created()
	{
		m_timerComp = AddComponent<TimerComponent>();
		m_moduleLibraryBookTags.SetOnAddAction(OnAddTagCell);
		bind.SetAction("onClickClose", OnClickClose);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timerComp?.ClearTimer();
	}

	private void OnClickClose()
	{
		if (m_collected)
		{
			LibraryBookPageUtil.ShowLibraryReadingPage(m_bookGroupId);
		}
	}

	private void OnAddTagCell(GameObject go, int index, bool isReload, cellLibraryTag cell)
	{
		cell.SetData(m_categoryList.get_Item(index));
	}

	public void RefreshDisplay(int bookGroupId, bool isFirst)
	{
		m_bookGroupId = bookGroupId;
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(bookGroupId);
		if (data == null)
		{
			return;
		}
		if (m_anim != null)
		{
			m_anim.Stop();
			if (isFirst)
			{
				m_timerComp.RemoveTimer("openAnim");
				m_timerComp.AddTimerOnce("openAnim", (float delta) =>
				{
					if (m_anim != null)
					{
						m_anim.Play("anim_Nbag_tips_in");
					}
				}, 0.1f);
			}
			else
			{
				m_anim.Play("anim_Nbag_tips_change");
			}
		}
		bind.SetString("txtBookGroupName", data.name?.value ?? string.Empty);
		int num = ((data.subId != null) ? data.subId.Count : 0);
		int seriesCollectedCount = LibraryBookStore.GetStore().GetSeriesCollectedCount(bookGroupId);
		bind.SetString("txtCollected", seriesCollectedCount + "/" + num);
		bind.SetString("txtDesc", data.intro?.value ?? string.Empty);
		m_categoryList = data.category;
		bind.SetBool("unCollected", seriesCollectedCount == 0);
		m_collected = seriesCollectedCount != 0;
		m_activeUnLockBtn.Value = m_collected;
		m_activeLockBtn.Value = !m_collected;
		bind.SetBool("active_lock", !m_collected);
		m_moduleLibraryBookTags.Count = 0;
		if (m_categoryList != null && m_categoryList.Count > 0)
		{
			m_moduleLibraryBookTags.Count = m_categoryList.Count;
		}
		string[] icon = data.icon;
		if (icon != null && icon.Length != 0)
		{
			bind.SetString("img_item", icon[0]);
			bind.SetBool("active_img", val: true);
		}
		else
		{
			bind.SetBool("active_img", val: false);
		}
	}
}
