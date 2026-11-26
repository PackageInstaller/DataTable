using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class EntrustTaskNewDungeonItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string GB_LOCK = "gb_lock";

	private const string TXT_LOCK = "txt_lock";

	private const string GB_COMPLETE = "gb_complete";

	private const string TXT_TASK_NAME = "txt_taskName";

	private const string REDDOT_NORMAL = "reddotNormal";

	private const string GB_SELECT = "gb_select";

	private const string TXT_SUB_NAME = "txt_subName";

	private const string GB_INFO = "gb_info";

	private const string GB_EMPTY = "gb_empty";

	private const string TXT_EMPTY = "txt_empty";

	private const string TXT_COMPLETE = "txt_complete";

	private const string BG = "bg";

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_gbLock;

	private LTextMeshProUGUIBinderWrap<string> m_txtLock;

	private GameObjectBinderWrapBool m_gbComplete;

	private LTextMeshProUGUIBinderWrap<string> m_txtTaskName;

	private GameObjectBinderWrapBool m_gbSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtSubName;

	private GameObjectBinderWrapBool m_gbInfo;

	private GameObjectBinderWrapBool m_gbEmpty;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	private LTextMeshProUGUIBinderWrap<string> m_txtComplete;

	private LImageBinderWrap<string> m_bg;

	private EntrustTaskNewStore store;

	private RectTransform reddotNormal;

	private LImage m_img_icon;

	public PageEntrustTaskNewItemComp Comp = new PageEntrustTaskNewItemComp();

	public PageEntrustTaskNew.ItemInfo Info;

	private Action<EntrustTaskNewDungeonItem> m_clickCall;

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

	public void SetData(PageEntrustTaskNew.ItemInfo info, Action<EntrustTaskNewDungeonItem> clickCall, int index)
	{
		Info = info;
		m_clickCall = clickCall;
		Comp.Update(Info);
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
