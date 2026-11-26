using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceInfo : UIModule
{
	protected const string SLIDER_COLOR = "sliderColor";

	protected const string TXT_EXPSLIDER_VALUE = "txt_expsliderValue";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_LEVEL_LIMIT = "txt_levelLimit";

	protected const string TXT_EXP = "txt_exp";

	protected const string TXT_MAX_EXP = "txt_maxExp";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_LOCK_ICON = "active_lockIcon";

	protected const string CLICK_LOCK_BTN = "click_lockBtn";

	protected const string LIST_STAR = "list_star";

	protected const string MODULE_ATT = "moduleAtt";

	protected const string LIST_SKILL = "list_Skill";

	protected const string TXT_DESC = "txt_desc";

	protected const string CLICK_INFO = "click_info";

	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_DESC = "active_desc";

	protected const string IMG_HEAD = "img_head";

	protected const string ACTIVE_IMG_HEAD = "active_imgHead";

	protected const string ACTIVE_MAX_BTN = "active_MaxBtn";

	protected const string CLICK_MAX_BTN = "click_MaxBtn";

	protected const string MAX_BTN_IS_ON = "MaxBtn_isOn";

	protected LImageBinderWrapColor m_sliderColor;

	protected LImageBinderWrapFloat m_txtExpsliderValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelLimit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxExp;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeLockIcon;

	protected LButtonBinderWrap<UnityAction> m_clickLockBtn;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected UIBindingBinderWrap<ModuleSoulEssenceAttr> m_moduleAtt;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_listSkill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_clickInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeDesc;

	protected LImageBinderWrap<string> m_imgHead;

	protected GameObjectBinderWrapBool m_activeImgHead;

	protected GameObjectBinderWrapBool m_activeMaxBtn;

	protected LToggleBinderWrap<UnityAction<bool>> m_clickMaxBtn;

	protected LToggleBinderWrapBool m_maxBtnIsOn;

	protected const string STORY_REDDOT_NORMAL = "storyReddotNormal";

	protected RectTransform m_storyReddotNormal;

	private static readonly Color MaxSliderColor = new Color(1f, 1f, 1f, 1f);

	private int m_soulEssenceGuid;

	private int m_soulEssenceConfigId;

	private bool m_isPreview;

	private bool m_isMaxPreview;

	private int m_curStarNum;

	private readonly List<CellSoulEssenceSkillItemParams> m_SkillData = new List<CellSoulEssenceSkillItemParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_storyReddotNormal = bind.GetComponent<RectTransform>("storyReddotNormal");
		m_sliderColor = new LImageBinderWrapColor("sliderColor", bind);
		m_txtExpsliderValue = new LImageBinderWrapFloat("txt_expsliderValue", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtLevelLimit = new LTextMeshProUGUIBinderWrap<string>("txt_levelLimit", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txt_exp", bind);
		m_txtMaxExp = new LTextMeshProUGUIBinderWrap<string>("txt_maxExp", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeLockIcon = new GameObjectBinderWrapBool("active_lockIcon", bind);
		m_clickLockBtn = new LButtonBinderWrap<UnityAction>("click_lockBtn", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_moduleAtt = new UIBindingBinderWrap<ModuleSoulEssenceAttr>("moduleAtt", bind, this);
		m_listSkill = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("list_Skill", bind, this);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_clickInfo = new LButtonBinderWrap<UnityAction>("click_info", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeDesc = new GameObjectBinderWrapBool("active_desc", bind);
		m_imgHead = new LImageBinderWrap<string>("img_head", bind);
		m_activeImgHead = new GameObjectBinderWrapBool("active_imgHead", bind);
		m_activeMaxBtn = new GameObjectBinderWrapBool("active_MaxBtn", bind);
		m_clickMaxBtn = new LToggleBinderWrap<UnityAction<bool>>("click_MaxBtn", bind);
		m_maxBtnIsOn = new LToggleBinderWrapBool("MaxBtn_isOn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
		m_moduleAtt.Dispose();
		m_listSkill.Dispose();
	}

	public override void Created()
	{
		m_clickInfo.Add = OnClickInfoBtn;
		m_clickLockBtn.Add = OnClickLockBtn;
		m_clickMaxBtn.Add = OnClickMaxBtn;
		m_listStar.SetOnAddAction(OnStarItemAdd);
		m_listSkill.SetOnAddAction(OnSkillItemAdd);
	}

	private void OnSkillItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		cell.Refresh(m_SkillData.get_Item(index));
	}

	private void OnStarItemAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		if (cell != null && index >= 0 && index < m_listStar.Count)
		{
			cell.Refresh(2, index < m_curStarNum);
		}
	}

	public void OnClickInfoBtn()
	{
		TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceConfigId);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("id", m_soulEssenceConfigId);
		UIManager.Open("pageSoulEssenceInfo", luaOptions);
	}

	public void OnClickLockBtn()
	{
		if (m_soulEssenceGuid == 0 || m_isPreview)
		{
			return;
		}
		bool flag = !m_activeLockIcon.Value;
		GameAudioManager.PlaySound(flag ? "Play_SFX_System_UI_General_Lock" : "Play_SFX_System_UI_General_Unlock");
		AzurWorld.SoulEssenceMgr.req_lockSoulEssence((uint)m_soulEssenceGuid, flag, (int errorCode, object _) =>
		{
			if (errorCode == 0)
			{
				RefreshView();
			}
		});
	}

	public void InitModule(ModuleSoulEssenceBasicInfoOptions data)
	{
		m_soulEssenceConfigId = data.soulEssenceConfigId;
		m_soulEssenceGuid = data.soulEssenceGuid;
		m_isPreview = data.isPreview;
		m_isMaxPreview = data.isMaxPreview;
		RefreshView();
		AzurWorld.RedDotMgr.BindRedDotRenderer($"SoulEssenceInfoDeatilStory_{m_soulEssenceConfigId}", m_storyReddotNormal.gameObject);
	}

	private void RefreshView()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem;
		if (m_isPreview)
		{
			m_activeLock.Value = false;
			m_activeMaxBtn.Value = true;
			m_maxBtnIsOn.Value = m_isMaxPreview;
			soulessenceItem = (m_isMaxPreview ? AzurWorld.SoulEssenceMgr.getPreviewMaxLevelSoulEssenceItem(m_soulEssenceConfigId) : AzurWorld.SoulEssenceMgr.getPreviewSoulEssenceItem(m_soulEssenceConfigId));
		}
		else
		{
			m_activeMaxBtn.Value = false;
			soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		if (data != null && data.textureFace != null && data.textureFace.Length != 0)
		{
			m_activeImgHead.Value = true;
			m_imgHead.Value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceConfigId).textureFace[0];
		}
		else
		{
			m_activeImgHead.Value = false;
		}
		m_SkillData.Clear();
		AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(soulessenceItem.soulEssenceId, soulessenceItem.star - 1);
		if (exclusiveSkill != null)
		{
			m_SkillData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill.skillName ?? string.Empty),
				skillLv = exclusiveSkill.skillLv,
				id = exclusiveSkill.id,
				skillEntryId = exclusiveSkill.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = data.validProfession,
				skillDesc = AzurWorld.SoulEssenceMgr.getExclusiveSkill(soulessenceItem.soulEssenceId, soulessenceItem.star - 1).skillDesc
			});
		}
		List<AccessoryManager.SkillEntry> skillEntry = AzurWorld.SoulEssenceMgr.getSkillEntry(soulessenceItem.soulEssenceId, soulessenceItem.star - 1);
		if (skillEntry.Count > 0)
		{
			for (int i = 0; i < skillEntry.Count; i++)
			{
				m_SkillData.Add(new CellSoulEssenceSkillItemParams
				{
					name = (skillEntry.get_Item(i).skillName ?? string.Empty),
					skillLv = skillEntry.get_Item(i).skillLv,
					id = skillEntry.get_Item(i).id,
					skillEntryId = skillEntry.get_Item(i).skillEntryId,
					locked = false,
					bExclusive = false
				});
			}
		}
		m_listSkill.Count = m_SkillData.Count;
		int level = soulessenceItem.level;
		int num = AzurWorld.SoulEssenceMgr.getMaxLevelByUnlockedRank(m_soulEssenceConfigId);
		if (m_isPreview)
		{
			num = AzurWorld.SoulEssenceMgr.MaxLevel;
		}
		bool flag = level >= num && num > 0;
		m_moduleAtt.Value.InitModule(soulessenceItem.soulEssenceId, soulessenceItem.level, soulessenceItem.star);
		int expMax = AzurWorld.SoulEssenceMgr.getExpMax(soulessenceItem.soulEssenceId, soulessenceItem.level);
		m_txtLevel.Value = level.ToString();
		m_txtLevelLimit.Value = num.ToString();
		if (flag)
		{
			m_txtExp.Value = AzurWorld.SoulEssenceMgr.getExpMax(soulessenceItem.soulEssenceId, soulessenceItem.level).ToString();
			m_txtMaxExp.Value = "/MAX";
			m_txtExpsliderValue.Value = 1f;
		}
		else
		{
			m_txtExp.Value = soulessenceItem.exp.ToString();
			float value = ((expMax > 0) ? Mathf.Clamp01((float)soulessenceItem.exp / (float)expMax) : 0f);
			m_txtExpsliderValue.Value = value;
			m_sliderColor.Value = (flag ? MaxSliderColor : Color.white);
			m_txtMaxExp.Value = "/" + expMax;
		}
		m_txtName.Value = data.name.value;
		m_activeLockIcon.Value = soulessenceItem.bLock;
		m_activeDesc.Value = data.desc.value != string.Empty;
		m_txtDesc.Value = data.desc.value;
		m_curStarNum = soulessenceItem.star - 1;
		m_listStar.Count = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal - 1;
	}

	private void OnClickMaxBtn(bool isOn)
	{
		if (!isOn)
		{
			InitModule(new ModuleSoulEssenceBasicInfoOptions
			{
				soulEssenceConfigId = m_soulEssenceConfigId,
				soulEssenceGuid = 0,
				isPreview = true,
				isMaxPreview = false
			});
		}
		else
		{
			InitModule(new ModuleSoulEssenceBasicInfoOptions
			{
				soulEssenceConfigId = m_soulEssenceConfigId,
				soulEssenceGuid = 0,
				isPreview = true,
				isMaxPreview = true
			});
		}
	}

	public bool GetIsMaxPreview()
	{
		return m_isMaxPreview;
	}
}
