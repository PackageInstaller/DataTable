using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class EntrustTaskNewKiboItem : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string GB_LOCK = "gb_lock";

	protected const string TXT_LOCK = "txt_lock";

	protected const string GB_COMPLETE = "gb_complete";

	protected const string TXT_TASK_NAME = "txt_taskName";

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string GB_SELECT = "gb_select";

	protected const string TXT_SUB_NAME = "txt_subName";

	protected const string GB_INFO = "gb_info";

	protected const string GB_EMPTY = "gb_empty";

	protected const string TXT_EMPTY = "txt_empty";

	protected const string TXT_COMPLETE = "txt_complete";

	protected const string BG = "bg";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_gbLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected GameObjectBinderWrapBool m_gbComplete;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskName;

	protected GameObjectBinderWrapBool m_gbSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubName;

	protected GameObjectBinderWrapBool m_gbInfo;

	protected GameObjectBinderWrapBool m_gbEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtComplete;

	protected LImageBinderWrap<string> m_bg;

	private EntrustTaskNewStore store;

	private RectTransform reddotNormal;

	public PageEntrustTaskNewItemComp Comp = new PageEntrustTaskNewItemComp();

	public PageEntrustTaskNew.ItemInfo Info;

	private Action<EntrustTaskNewKiboItem> m_clickCall;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_gbLock = new GameObjectBinderWrapBool("gb_lock", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_gbComplete = new GameObjectBinderWrapBool("gb_complete", bind);
		m_txtTaskName = new LTextMeshProUGUIBinderWrap<string>("txt_taskName", bind);
		m_gbSelect = new GameObjectBinderWrapBool("gb_select", bind);
		m_txtSubName = new LTextMeshProUGUIBinderWrap<string>("txt_subName", bind);
		m_gbInfo = new GameObjectBinderWrapBool("gb_info", bind);
		m_gbEmpty = new GameObjectBinderWrapBool("gb_empty", bind);
		m_txtEmpty = new LTextMeshProUGUIBinderWrap<string>("txt_empty", bind);
		m_txtComplete = new LTextMeshProUGUIBinderWrap<string>("txt_complete", bind);
		m_bg = new LImageBinderWrap<string>("bg", bind);
	}

	public override void Created()
	{
		store = StoreManager.GetStore<EntrustTaskNewStore>();
		reddotNormal = bind.Get<RectTransform>("reddotNormal");
		gameObject.GetComponent<LButton>().onClick.AddListener(OnClick);
		Comp.store = store;
		Comp.m_gbLock = m_gbLock;
		Comp.m_gbComplete = m_gbComplete;
		Comp.reddotNormal = reddotNormal;
		Comp.m_txtTaskName = m_txtTaskName;
		Comp.m_gbSelect = m_gbSelect;
		Comp.store = store;
		Comp.m_imgIcon = m_imgIcon;
		Comp.m_gbEmpty = m_gbEmpty;
		Comp.m_gbInfo = m_gbInfo;
		Comp.m_bg = m_bg;
		Comp.Create(gameObject);
	}

	public void SetData(PageEntrustTaskNew.ItemInfo info, Action<EntrustTaskNewKiboItem> clickCall, int index)
	{
		Info = info;
		m_clickCall = clickCall;
		Comp.Update(info);
		if (info.Data != null)
		{
			m_txtSubName.Value = info.Data.subname;
			m_txtEmpty.Value = "";
		}
		else
		{
			m_txtEmpty.Value = TDWordsTable.Get("ui_train_task_empty");
		}
		if (Info.IsSelect)
		{
			OnClick();
		}
	}

	private void OnClick()
	{
		if (!(Info.Data == null))
		{
			Comp.OnClick();
			m_clickCall(this);
		}
	}
}
