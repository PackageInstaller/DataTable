using AK.Wwise;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellAnnouncementTitle : UIModule
{
	private const string GO_ACTIVE = "go_active";

	private const string GO_NORMAL = "go_normal";

	private const string TITLE = "title";

	private const string TITLE2 = "title2";

	private const string ONCLICK_SELECT = "onclick_select";

	private GameObjectBinderWrapBool m_goActive;

	private GameObjectBinderWrapBool m_goNormal;

	private LTextMeshProUGUIBinderWrap<string> m_title;

	private LTextMeshProUGUIBinderWrap<string> m_title2;

	private LButtonBinderWrap<UnityAction> onclick_select;

	private const string POS_GO = "pos_go";

	private const string REDDOTNEW = "reddotNew";

	private RectTransform m_reddotNew;

	private RectTransform m_posGo;

	private const string REDDOT_DEF_FORMAT = "Announcement_{0}";

	private const string SOUND_TAB_CLICK = "Play_SFX_System_UI_Post_Menu_Tab_Click";

	private const float TWEEN_DURATION = 0.443f;

	private const int CURVE_INDEX = 0;

	private const float SELECT_POS_X = 230.6f;

	private int m_id;

	private int m_cacheId;

	private bool m_isSampleType;

	private Tweener m_selectTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_title2 = new LTextMeshProUGUIBinderWrap<string>("title2", bind);
		onclick_select = new LButtonBinderWrap<UnityAction>("onclick_select", bind);
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_posGo = bind.GetComponent<RectTransform>("pos_go");
	}

	public override void Created()
	{
		onclick_select.Add = OnClick_Select;
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_selectTween != null)
		{
			m_selectTween.Kill();
			m_selectTween = null;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public void Refresh(int _id)
	{
		m_id = _id;
		if (m_cacheId != m_id)
		{
			m_cacheId = m_id;
			if (CheckShowRedDot())
			{
				string reddotKey = $"Announcement_{m_id}";
				RegisterReddot(m_reddotNew, reddotKey);
			}
			else if (m_reddotNew != null)
			{
				m_reddotNew.gameObject.SetActive(value: false);
			}
		}
		InitTitle();
	}

	private void OnClick_Select()
	{
		if (parent is ModuleAnnounceScrollView moduleAnnounceScrollView)
		{
			int selectTitleId = moduleAnnounceScrollView.GetSelectTitleId();
			m_isSampleType = m_id == selectTitleId;
			if (!m_isSampleType)
			{
				moduleAnnounceScrollView.OnClick_SelectTitle(m_id);
				moduleAnnounceScrollView.OnPlayAnim();
				AudioManager.Play("Play_SFX_System_UI_Post_Menu_Tab_Click");
				DoSelectTween();
			}
		}
	}

	private bool CheckShowRedDot()
	{
		if (parent is ModuleAnnounceScrollView moduleAnnounceScrollView)
		{
			return moduleAnnounceScrollView.CheckShowRedDot();
		}
		return false;
	}

	private void InitTitle()
	{
		string value = string.Empty;
		AnnouncementStore announcementStore = Singleton<AnnouncementManager>.Instance.GetAnnouncementStore();
		if (announcementStore != null)
		{
			AnnouncementDataBase announcementDataById = announcementStore.GetAnnouncementDataById(m_id);
			if (announcementDataById != null)
			{
				value = announcementDataById.GetTitle();
			}
		}
		m_title.Value = value;
		m_title2.Value = value;
	}

	public void DoSelectTween()
	{
		ModuleAnnounceScrollView parentModule = parent as ModuleAnnounceScrollView;
		Vector2 anchoredPosition = m_posGo.anchoredPosition;
		AnimationCurve animCurve = parentModule.OnGetAnnounceTweenCurve(0);
		if (m_selectTween != null)
		{
			m_selectTween.Kill();
		}
		m_selectTween = DOTween.To(() => parentModule.GetPosSelect().y, (float v) =>
		{
			parentModule.SetPosSelect(new Vector3(230.6f, v, 0f));
		}, anchoredPosition.y, 0.443f).SetEase(animCurve).SetAutoKill(autoKillOnCompletion: true);
		m_selectTween.Play();
	}

	private void RegisterReddot(RectTransform reddotGo, string reddotKey)
	{
		LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
		if (parent is ModuleAnnounceScrollView moduleAnnounceScrollView && moduleAnnounceScrollView.CheckShowRedDot())
		{
			if (l_ReddotManager != null && reddotGo != null)
			{
				l_ReddotManager.DoAction("registerReddot", reddotGo, reddotKey);
			}
		}
		else
		{
			reddotGo.gameObject.SetActive(value: false);
		}
	}

	private void UnregisterReddot(RectTransform reddotGo)
	{
		if (!(reddotGo == null))
		{
			LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
			if (l_ReddotManager != null)
			{
				l_ReddotManager.DoAction("Unregister", reddotGo);
			}
		}
	}

	public int GetTitleId()
	{
		return m_cacheId;
	}

	public void SetSelectState(bool active)
	{
		m_goActive.Value = active;
		m_goNormal.Value = !active;
	}
}
