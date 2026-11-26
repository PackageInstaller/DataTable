using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class EntrustTaskNewRoleItem : UIModule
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

	protected const string IMG_ICON1 = "img_icon1";

	protected const string ACTIVE_UP = "active_up";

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

	protected GameObjectBinderWrapBool m_activeUp;

	private EntrustTaskNewStore store;

	private RectTransform reddotNormal;

	public PageEntrustTaskNewItemComp Comp = new PageEntrustTaskNewItemComp();

	private RectTransform m_img_icon1;

	private LButton m_button;

	private LTriggerAudioType m_originalAudioType;

	public PageEntrustTaskNew.ItemInfo Info;

	private Action<EntrustTaskNewRoleItem> m_clickCall;

	private Vector2 m_img_icon1InitPos;

	private float m_img_icon1InitScale;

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
		m_activeUp = new GameObjectBinderWrapBool("active_up", bind);
	}

	public override void Created()
	{
		store = StoreManager.GetStore<EntrustTaskNewStore>();
		reddotNormal = bind.Get<RectTransform>("reddotNormal");
		m_button = gameObject.GetComponent<LButton>();
		m_originalAudioType = m_button.m_triggerAudioType;
		m_button.onClick.AddListener(OnClick);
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
		m_img_icon1 = bind.Get<RectTransform>("img_icon1");
		m_img_icon1InitPos = m_img_icon1.localPosition;
		m_img_icon1InitScale = m_img_icon1.localScale.x;
	}

	public void SetData(PageEntrustTaskNew.ItemInfo info, Action<EntrustTaskNewRoleItem> clickCall, int index)
	{
		Info = info;
		m_clickCall = clickCall;
		info.Item = this;
		Comp.Update(Info);
		m_activeUp.Value = info.IsUp;
		Vector2 img_icon1InitPos = m_img_icon1InitPos;
		float num = m_img_icon1InitScale;
		if (Info.Data.pic2Param != null && Info.Data.pic2Param.Count >= 2)
		{
			img_icon1InitPos.x = Info.Data.pic2Param.get_Item(0);
			img_icon1InitPos.y = Info.Data.pic2Param.get_Item(1);
			if (Info.Data.pic2Param.Count > 2)
			{
				num = Info.Data.pic2Param.get_Item(2);
			}
		}
		m_img_icon1.localScale = new Vector3(num, num, num);
		m_img_icon1.localPosition = img_icon1InitPos;
		if (Info.IsSelect)
		{
			OnClick();
		}
		RefreshSelectionState();
	}

	public void RefreshSelectionState()
	{
		Comp.RefreshState();
		m_button.m_triggerAudioType = (Info.IsSelect ? LTriggerAudioType.NONE : m_originalAudioType);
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
