using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceSkillItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LV = "txt_lv";

	protected const string ACTIVE_EXCLUSEIVE_ROOT = "active_excluseiveRoot";

	protected const string ACTIVE_PROFESSION = "active_profession";

	protected const string IMG_PROFESSION = "img_profession";

	protected const string TXT_PROFESSION = "txt_profession";

	protected const string CLICK_ITEM = "click_item";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_CUR_LV = "active_curLv";

	protected const string ACTIVE_NEXT_LV = "active_nextLv";

	protected const string TXT_NEXT_LV = "txt_nextLv";

	protected const string TXT_SKILL_DESC = "txt_skillDesc";

	protected const string TXT_NEXT_LV_UP = "txt_nextLvUp";

	protected const string ACTIVE_EXCULSIVE_BG = "active_exculsiveBG";

	protected const string ACTIVE_NORMAL_BG = "active_normalBG";

	protected const string ACTIVE_LAST_LV = "active_last_lv";

	protected const string TXT_LAST_BASE_LV = "txt_last_base_lv";

	protected const string TXT_LAST_LV = "txt_lastLv";

	protected const string ACTIVE_MAX = "active_max";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected GameObjectBinderWrapBool m_activeExcluseiveRoot;

	protected GameObjectBinderWrapBool m_activeProfession;

	protected LImageBinderWrap<string> m_imgProfession;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProfession;

	protected LButtonBinderWrap<UnityAction> m_clickItem;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeCurLv;

	protected GameObjectBinderWrapBool m_activeNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLvUp;

	protected GameObjectBinderWrapBool m_activeExculsiveBg;

	protected GameObjectBinderWrapBool m_activeNormalBg;

	protected GameObjectBinderWrapBool m_activeLastLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastBaseLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastLv;

	protected GameObjectBinderWrapBool m_activeMax;

	protected const string BTN_GAMEPAD_SCROLL = "btn_gamepadScroll";

	protected const string STATE_CONTROLLER = "stateController";

	protected const string CONTENT_RECT = "ContentRect";

	protected const string BTN_RAYCAST_TARGET = "btn_raycastTarget";

	protected LButton m_btnGamepadScroll;

	protected LUIStateController m_stateController;

	protected RectTransform m_contentRect;

	protected LHitArea m_btnRaycastTarget;

	private const string IMG_PROFESSION_BG_MATCH = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_3_s.png";

	private const string IMG_PROFESSION_BG_NORMAL = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_8_s.png";

	private static readonly Color ColorProfessionBgNormal = new Color(0f, 0f, 0f, 20f / 255f);

	private static readonly Color ColorProfessionIconBgNormal = new Color(0f, 0f, 0f, 0f);

	private static readonly Color ColorProfessionBgMatch = new Color(11f / 255f, 166f / 255f, 1f / 3f, 0.6f);

	private static readonly Color ColorProfessionBgUnmatch = new Color(1f, 20f / 255f, 20f / 255f, 0.6f);

	private CellSoulEssenceSkillItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepadScroll = bind.GetComponent<LButton>("btn_gamepadScroll");
		m_stateController = bind.GetComponent<LUIStateController>("stateController");
		m_contentRect = bind.GetComponent<RectTransform>("ContentRect");
		m_btnRaycastTarget = bind.GetComponent<LHitArea>("btn_raycastTarget");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_activeExcluseiveRoot = new GameObjectBinderWrapBool("active_excluseiveRoot", bind);
		m_activeProfession = new GameObjectBinderWrapBool("active_profession", bind);
		m_imgProfession = new LImageBinderWrap<string>("img_profession", bind);
		m_txtProfession = new LTextMeshProUGUIBinderWrap<string>("txt_profession", bind);
		m_clickItem = new LButtonBinderWrap<UnityAction>("click_item", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeCurLv = new GameObjectBinderWrapBool("active_curLv", bind);
		m_activeNextLv = new GameObjectBinderWrapBool("active_nextLv", bind);
		m_txtNextLv = new LTextMeshProUGUIBinderWrap<string>("txt_nextLv", bind);
		m_txtSkillDesc = new LTextMeshProUGUIBinderWrap<string>("txt_skillDesc", bind);
		m_txtNextLvUp = new LTextMeshProUGUIBinderWrap<string>("txt_nextLvUp", bind);
		m_activeExculsiveBg = new GameObjectBinderWrapBool("active_exculsiveBG", bind);
		m_activeNormalBg = new GameObjectBinderWrapBool("active_normalBG", bind);
		m_activeLastLv = new GameObjectBinderWrapBool("active_last_lv", bind);
		m_txtLastBaseLv = new LTextMeshProUGUIBinderWrap<string>("txt_last_base_lv", bind);
		m_txtLastLv = new LTextMeshProUGUIBinderWrap<string>("txt_lastLv", bind);
		m_activeMax = new GameObjectBinderWrapBool("active_max", bind);
	}

	public LButton GetGamepadScrollButton()
	{
		if (!m_btnGamepadScroll)
		{
			return null;
		}
		return m_btnGamepadScroll;
	}

	public override void Created()
	{
		m_clickItem.Add = OnClickItem;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickItem.Remove = OnClickItem;
	}

	public void Refresh(CellSoulEssenceSkillItemParams data)
	{
		m_contentRect.anchoredPosition = Vector2.zero;
		int maxSkillLv = TDSkillEntryTable.GetMaxSkillLv(data.skillEntryId);
		data.skillLv = Math.Min(data.skillLv, maxSkillLv);
		data.nextSkillLv = Math.Min(data.nextSkillLv, maxSkillLv);
		m_data = data;
		if (data.bExclusive)
		{
			m_activeExculsiveBg.Value = true;
			m_activeNormalBg.Value = false;
			m_txtSkillDesc.Value = data.skillDesc;
			if (data.Profession != 0)
			{
				m_activeProfession.Value = true;
				TDProfession data2 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data.Profession);
				string arg = ((data2.id != 0) ? data2.name.value : string.Empty);
				m_imgProfession.Value = data2.icon[3];
				m_txtProfession.Value = TDWordsTable.Get("soul_essence_skill_effect_target", arg);
				if (data.heroGuid == 0L)
				{
					m_stateController.SetToUIState("0");
				}
				else
				{
					int position = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(data.heroGuid).configId).position;
					m_stateController.SetToUIState((position == data.Profession) ? "2" : "1");
				}
			}
			else
			{
				m_activeProfession.Value = false;
			}
		}
		else
		{
			m_activeExculsiveBg.Value = false;
			m_activeNormalBg.Value = true;
			m_activeProfession.Value = false;
		}
		m_activeLock.Value = data.locked;
		m_txtName.Value = data.name;
		m_txtLv.Value = "Lv." + data.skillLv;
		m_imgIcon.Value = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(data.id).icon[0];
		if (data.nextSkillLv > data.skillLv)
		{
			m_activeNextLv.Value = true;
			m_activeLastLv.Value = false;
			m_activeCurLv.Value = false;
			m_txtNextLv.Value = "Lv." + data.nextSkillLv;
			m_txtNextLvUp.Value = (data.nextSkillLv - data.skillLv).ToString();
		}
		else if (data.nextSkillLv < data.skillLv && data.bNeedCompare)
		{
			m_activeNextLv.Value = false;
			m_activeLastLv.Value = true;
			m_activeCurLv.Value = false;
			m_txtLastBaseLv.Value = "Lv." + data.nextSkillLv;
			m_txtLastLv.Value = (data.skillLv - data.nextSkillLv).ToString();
		}
		else
		{
			m_activeNextLv.Value = false;
			m_activeLastLv.Value = false;
			m_activeCurLv.Value = true;
		}
		m_activeMax.Value = ((m_activeNextLv.Value || m_activeLastLv.Value) ? (data.nextSkillLv == maxSkillLv) : (data.skillLv == maxSkillLv));
	}

	private void OnClickItem()
	{
		if (!m_data.locked && !m_data.bExclusive)
		{
			PageSkillEntryTipsOptions pageSkillEntryTipsOptions = ClassManager.Get<PageSkillEntryTipsOptions>();
			pageSkillEntryTipsOptions.id = m_data.id;
			pageSkillEntryTipsOptions.skillEntryId = m_data.skillEntryId;
			pageSkillEntryTipsOptions.Lv = m_data.skillLv;
			pageSkillEntryTipsOptions.locked = m_data.locked;
			UIManager.Open("pageSkillEntryTips", pageSkillEntryTipsOptions);
		}
	}
}
