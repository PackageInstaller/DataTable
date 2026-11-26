using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceSkillItemDoubleLine : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LV = "txt_lv";

	protected const string ACTIVE_PROFESSION = "active_profession";

	protected const string IMG_PROFESSION = "img_profession";

	protected const string TXT_PROFESSION = "txt_profession";

	protected const string IMG_PROFESSION_BG = "img_professionBg";

	protected const string COLOR_PROFESSION_BG = "color_professionBg";

	protected const string COLOR_PROFESSION_ICON_BG = "color_professionIconBg";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_NEXT_LV = "active_nextLv";

	protected const string TXT_NEXT_LV = "txt_nextLv";

	protected const string TXT_SKILL_DESC = "txt_skillDesc";

	protected const string TXT_NEXT_LV_UP = "txt_nextLvUp";

	protected const string ACTIVE_PROFESSION_BG = "active_professionBg";

	protected const string ACTIVE_SINGLE_SCROLLBG = "active_singleScrollbg";

	protected const string ACTIVE_DOUBLE_SCROLLBG = "active_doubleScrollbg";

	protected const string ACTIVE_EXCULSIVE = "active_exculsive";

	protected const string ACTIVE_LAST_LV = "active_last_lv";

	protected const string TXT_LAST_BASE_LV = "txt_last_base_lv";

	protected const string TXT_LAST_LV = "txt_lastLv";

	protected const string ACTIVE_MAX = "active_max";

	protected const string ACTIVE_CUR_LV = "active_curLv";

	protected const string ACTIVE_NORMAL_LINE = "active_normalLine";

	protected const string ACTIVE_SINGLE_LINE = "active_singleLine";

	protected const string IMG_SINGLE_LINE = "img_singleLine";

	protected const string ACTIVE_DOUBLE_LINE = "active_doubleLine";

	protected const string IMG_DOUBLE_LINE = "img_doubleLine";

	protected const string CLICK_ITEM = "click_item";

	protected const string ON_POINT_ENTER = "OnPointEnter";

	protected const string ON_POINT_LEAVE = "OnPointLeave";

	protected const string IMG_SINGLE_ALPHA = "imgSingle_alpha";

	protected const string IMG_DOUBLE_ALPHA = "imgDouble_alpha";

	protected const string ACTIVE_STAR1 = "active_star1";

	protected const string ACTIVE_STAR2 = "active_star2";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected GameObjectBinderWrapBool m_activeProfession;

	protected LImageBinderWrap<string> m_imgProfession;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProfession;

	protected LImageBinderWrap<string> m_imgProfessionBg;

	protected LImageBinderWrapColor m_colorProfessionBg;

	protected LImageBinderWrapColor m_colorProfessionIconBg;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLvUp;

	protected GameObjectBinderWrapBool m_activeProfessionBg;

	protected GameObjectBinderWrapBool m_activeSingleScrollbg;

	protected GameObjectBinderWrapBool m_activeDoubleScrollbg;

	protected GameObjectBinderWrapBool m_activeExculsive;

	protected GameObjectBinderWrapBool m_activeLastLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastBaseLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastLv;

	protected GameObjectBinderWrapBool m_activeMax;

	protected GameObjectBinderWrapBool m_activeCurLv;

	protected GameObjectBinderWrapBool m_activeNormalLine;

	protected GameObjectBinderWrapBool m_activeSingleLine;

	protected LImageBinderWrap<string> m_imgSingleLine;

	protected GameObjectBinderWrapBool m_activeDoubleLine;

	protected LImageBinderWrap<string> m_imgDoubleLine;

	protected LButtonBinderWrap<UnityAction> m_clickItem;

	protected LButtonBinderWrap<UnityAction> m_onPointEnter;

	protected LButtonBinderWrap<UnityAction> m_onPointLeave;

	protected LImageBinderWrapColor m_imgSingleAlpha;

	protected LImageBinderWrapColor m_imgDoubleAlpha;

	protected GameObjectBinderWrapBool m_activeStar1;

	protected GameObjectBinderWrapBool m_activeStar2;

	protected const string BTN_BG = "btn_bg";

	protected const string CONTENT_RECT = "ContentRect";

	protected LButton m_btnBg;

	protected RectTransform m_contentRect;

	private const string IMG_NORMAL_SKILL_BG = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_1_s.png";

	private const string IMG_SINGLE_LINE_NORMAL_BG = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_7.png";

	private const string IMG_SINGLE_LINE_SELECTED_BG = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_10.png";

	private const string IMG_DOUBLE_LINE_NORMAL_BG = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_4.png";

	private const string IMG_DOUBLE_LINE_SELECTED_BG = "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_6.png";

	private const int MAX_SINGLE_LINE_NAME_LENGTH = 7;

	private const int NORMAL_SINGLE_LINE_NAME_LENGTH = 10;

	private const string IMG_PROFESSION_BG_MATCH = "UI/Atlas/PageSoulEssence/tex_soulessence_lingziinfo_tagbg_frame_3_s.png";

	private const string IMG_PROFESSION_BG_NORMAL = "UI/Atlas/PageSoulEssence/tex_soulessence_lingziinfo_tagbg_frame_8_s.png";

	private static readonly Color ColorProfessionBgNormal = new Color(0f, 0f, 0f, 20f / 255f);

	private static readonly Color ColorProfessionIconBgNormal = new Color(0f, 0f, 0f, 0f);

	private static readonly Color ColorProfessionBgMatch = new Color(11f / 255f, 166f / 255f, 1f / 3f, 0.6f);

	private static readonly Color ColorProfessionBgUnmatch = new Color(1f, 20f / 255f, 20f / 255f, 0.6f);

	private CellSoulEssenceSkillItemParams m_data;

	private bool m_isSingleLine;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnBg = bind.GetComponent<LButton>("btn_bg");
		m_contentRect = bind.GetComponent<RectTransform>("ContentRect");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_activeProfession = new GameObjectBinderWrapBool("active_profession", bind);
		m_imgProfession = new LImageBinderWrap<string>("img_profession", bind);
		m_txtProfession = new LTextMeshProUGUIBinderWrap<string>("txt_profession", bind);
		m_imgProfessionBg = new LImageBinderWrap<string>("img_professionBg", bind);
		m_colorProfessionBg = new LImageBinderWrapColor("color_professionBg", bind);
		m_colorProfessionIconBg = new LImageBinderWrapColor("color_professionIconBg", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeNextLv = new GameObjectBinderWrapBool("active_nextLv", bind);
		m_txtNextLv = new LTextMeshProUGUIBinderWrap<string>("txt_nextLv", bind);
		m_txtSkillDesc = new LTextMeshProUGUIBinderWrap<string>("txt_skillDesc", bind);
		m_txtNextLvUp = new LTextMeshProUGUIBinderWrap<string>("txt_nextLvUp", bind);
		m_activeProfessionBg = new GameObjectBinderWrapBool("active_professionBg", bind);
		m_activeSingleScrollbg = new GameObjectBinderWrapBool("active_singleScrollbg", bind);
		m_activeDoubleScrollbg = new GameObjectBinderWrapBool("active_doubleScrollbg", bind);
		m_activeExculsive = new GameObjectBinderWrapBool("active_exculsive", bind);
		m_activeLastLv = new GameObjectBinderWrapBool("active_last_lv", bind);
		m_txtLastBaseLv = new LTextMeshProUGUIBinderWrap<string>("txt_last_base_lv", bind);
		m_txtLastLv = new LTextMeshProUGUIBinderWrap<string>("txt_lastLv", bind);
		m_activeMax = new GameObjectBinderWrapBool("active_max", bind);
		m_activeCurLv = new GameObjectBinderWrapBool("active_curLv", bind);
		m_activeNormalLine = new GameObjectBinderWrapBool("active_normalLine", bind);
		m_activeSingleLine = new GameObjectBinderWrapBool("active_singleLine", bind);
		m_imgSingleLine = new LImageBinderWrap<string>("img_singleLine", bind);
		m_activeDoubleLine = new GameObjectBinderWrapBool("active_doubleLine", bind);
		m_imgDoubleLine = new LImageBinderWrap<string>("img_doubleLine", bind);
		m_clickItem = new LButtonBinderWrap<UnityAction>("click_item", bind);
		m_onPointEnter = new LButtonBinderWrap<UnityAction>("OnPointEnter", bind);
		m_onPointLeave = new LButtonBinderWrap<UnityAction>("OnPointLeave", bind);
		m_imgSingleAlpha = new LImageBinderWrapColor("imgSingle_alpha", bind);
		m_imgDoubleAlpha = new LImageBinderWrapColor("imgDouble_alpha", bind);
		m_activeStar1 = new GameObjectBinderWrapBool("active_star1", bind);
		m_activeStar2 = new GameObjectBinderWrapBool("active_star2", bind);
	}

	public override void Created()
	{
		m_clickItem.Add = OnClickItem;
		m_onPointEnter.Add = OnPointEnter;
		m_onPointLeave.Add = OnPointLeave;
		if (m_btnBg != null)
		{
			m_btnBg.onSelected.AddListener(OnSelected);
			m_btnBg.onDeselected.AddListener(OnDeselected);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickItem.Remove = OnClickItem;
		m_onPointEnter.Remove = OnPointEnter;
		m_onPointLeave.Remove = OnPointLeave;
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
			m_activeExculsive.Value = true;
			m_activeNormalLine.Value = false;
			m_txtSkillDesc.Value = data.skillDesc;
			m_activeProfessionBg.Value = true;
			if (data.Profession != 0)
			{
				m_activeProfession.Value = true;
				TDProfession data2 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data.Profession);
				string arg = ((data2.id != 0) ? data2.name.value : string.Empty);
				m_txtProfession.Value = TDWordsTable.Get("soul_essence_skill_effect_target_double", arg);
				m_imgProfession.Value = data2.icon[3];
				if (data.heroGuid == 0L)
				{
					m_imgProfessionBg.Value = "UI/Atlas/PageSoulEssence/tex_soulessence_lingziinfo_tagbg_frame_8_s.png";
					m_colorProfessionBg.Value = ColorProfessionBgNormal;
					m_colorProfessionIconBg.Value = ColorProfessionIconBgNormal;
				}
				else
				{
					m_imgProfessionBg.Value = "UI/Atlas/PageSoulEssence/tex_soulessence_lingziinfo_tagbg_frame_3_s.png";
					Color value = ((TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(data.heroGuid).configId).position == data.Profession) ? ColorProfessionBgMatch : ColorProfessionBgUnmatch);
					m_colorProfessionBg.Value = value;
					m_colorProfessionIconBg.Value = value;
				}
			}
			else
			{
				m_activeProfession.Value = false;
			}
		}
		else
		{
			m_activeExculsive.Value = false;
			m_activeNormalLine.Value = true;
			m_activeProfessionBg.Value = false;
		}
		m_activeStar1.Value = data.bExclusive;
		m_activeStar2.Value = data.bExclusive;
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
		bool flag = ((m_activeNextLv.Value || m_activeLastLv.Value) ? (data.nextSkillLv == maxSkillLv) : (data.skillLv == maxSkillLv));
		m_activeMax.Value = flag;
		RefreshNameLineStyle(flag, selected: false);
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

	private void OnPointEnter()
	{
		RefreshNameLineBg(selected: true);
		RefreshNameLineAlpha(selected: true);
	}

	private void OnPointLeave()
	{
		RefreshNameLineBg(selected: false);
		RefreshNameLineAlpha(selected: false);
	}

	private void RefreshNameLineStyle(bool activeMax, bool selected)
	{
		int num = (activeMax ? 7 : 10);
		string text = m_data.name ?? string.Empty;
		m_isSingleLine = text.Length <= num;
		m_activeSingleLine.Value = m_isSingleLine;
		m_activeDoubleLine.Value = !m_isSingleLine;
		m_activeSingleScrollbg.Value = m_isSingleLine;
		m_activeDoubleScrollbg.Value = !m_isSingleLine;
		RefreshNameLineBg(selected);
		RefreshNameLineAlpha(selected);
	}

	private void RefreshNameLineBg(bool selected)
	{
		if (!m_data.bExclusive)
		{
			m_imgSingleLine.Value = (selected ? "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_10.png" : "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_1_s.png");
			m_imgDoubleLine.Value = (selected ? "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_6.png" : "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_1_s.png");
		}
		else
		{
			m_imgSingleLine.Value = (selected ? "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_10.png" : "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_7.png");
			m_imgDoubleLine.Value = (selected ? "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_6.png" : "Assets/Arts/UI/Page/SoulEssence/Stage/tex_soulessence_lingziinfo_tagbg_frame_4.png");
		}
	}

	private void RefreshNameLineAlpha(bool selected)
	{
		float a = ((m_data.bExclusive | selected) ? 1f : 0.5f);
		m_imgSingleAlpha.Value = new Color(1f, 1f, 1f, a);
		m_imgDoubleAlpha.Value = new Color(1f, 1f, 1f, a);
	}

	private void OnSelected()
	{
		if (m_activeProfession.Value)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselected()
	{
		if (m_activeProfession.Value)
		{
			inputActionBinding.enabled = false;
		}
	}
}
