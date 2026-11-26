using AK.Wwise;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellAnnouncementType : UIModule
{
	protected const string GO_ACTIVE = "go_active";

	protected const string GO_NORMAL = "go_normal";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected const string IS_SHOW = "isShow";

	protected GameObjectBinderWrapBool m_goActive;

	protected GameObjectBinderWrapBool m_goNormal;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected GameObjectBinderWrapBool m_isShow;

	protected const string MAIN_RIGHT_CONTENT_ANIM = "mainRightContentAnim";

	protected const string MAIN_LEFT_CONTENT_ANIM = "mainLeftContentAnim";

	protected const string REDDOT_NEW = "reddotNew";

	protected Animation m_mainRightContentAnim;

	protected Animation m_mainLeftContentAnim;

	protected RectTransform m_reddotNew;

	private bool m_isSampleType;

	private int m_type;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mainRightContentAnim = bind.GetComponent<Animation>("mainRightContentAnim");
		m_mainLeftContentAnim = bind.GetComponent<Animation>("mainLeftContentAnim");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_isShow = new GameObjectBinderWrapBool("isShow", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClick_Select;
	}

	public void Refresh(AnnouncementMenuData data)
	{
		m_type = data.type;
		m_isSampleType = data.isShow;
		m_isShow.Value = data.isShow;
		if ((parent.parent as PageAnnouncement).CheckShowRedDot())
		{
			string reddotKey = $"Announcement_tab_{m_type}";
			RegisterReddot(m_reddotNew, reddotKey);
		}
		else if (m_reddotNew != null)
		{
			m_reddotNew.gameObject.SetActive(value: false);
		}
	}

	private void OnClick_Select()
	{
		if (parent is ModuleAnnounceTypeList moduleAnnounceTypeList)
		{
			int selectType = moduleAnnounceTypeList.GetSelectType();
			m_isSampleType = m_type == selectType;
			if (!m_isSampleType)
			{
				moduleAnnounceTypeList.OnClick_SelectTitle(m_type);
				moduleAnnounceTypeList.OnPlayAnim();
				AudioManager.Play("Play_SFX_System_UI_Post_Menu_Type_Click");
				(parent.parent as PageAnnouncement).ResetSelectObj();
			}
		}
	}

	private void RegisterReddot(RectTransform reddotGo, string reddotKey)
	{
		LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
		if (l_ReddotManager != null && reddotGo != null)
		{
			l_ReddotManager.DoAction("registerReddot", reddotGo, reddotKey);
		}
		else
		{
			reddotGo.gameObject.SetActive(value: false);
		}
	}

	public int GetSelectType()
	{
		return m_type;
	}

	public void ChangeSelect(bool isActive)
	{
		m_goActive.Value = isActive;
		m_goNormal.Value = !isActive;
	}
}
