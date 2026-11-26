using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageNestEnemyDetail")]
public class PageNestEnemyDetail : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private NestEnemyDetailData m_data = new NestEnemyDetailData();

	private List<GameObject> m_StarList = new List<GameObject>();

	private List<LImage> m_AttributeList = new List<LImage>();

	private LList m_SkillList;

	private List<CellEnemySkillData> m_SkillDataList = new List<CellEnemySkillData>();

	private TableComponent<CellEnemySkill> m_SkillTable;

	private ModuleElement m_ModuleElement;

	private ModuleCommonTip m_ModuleCommonTip;

	private readonly Dictionary<int, string> m_DifficultyIconDict = new Dictionary<int, string>
	{
		{ 1, "UI/Icon/Explore/tex_explore_word_tipsrewards01.png" },
		{ 2, "UI/Icon/Explore/tex_explore_word_tipsrewards02.png" },
		{ 3, "UI/Icon/Explore/tex_explore_word_tipsrewards03.png" }
	};

	private readonly Dictionary<int, string> m_DifficultyBgDict = new Dictionary<int, string>
	{
		{ 1, "UI/Icon/Nest/tex_nestcoop_bg_dftips06.png" },
		{ 2, "UI/Icon/Nest/tex_nestcoop_bg_dftips07.png" },
		{ 3, "UI/Icon/Nest/tex_nestcoop_bg_dftips08.png" }
	};

	private readonly List<string> m_StarUINameList = new List<string> { "go_star_1", "go_star_2", "go_star_3", "go_star_4", "go_star_5" };

	private readonly List<string> m_AttributeUINameList = new List<string> { "img_attr_1", "img_attr_2" };

	private const string IMG_ENEMY = "Img_Enemy";

	private const string TXT_NAME = "Txt_Name";

	private const string TXT_DIFFICULTY = "Txt_Difficulty";

	private const string TXT_RECOMENDED_LV = "Txt_Recomended_Lv";

	private const string LIST_SKILLS = "List_Skills";

	private const string TXT_DESC = "Txt_Desc";

	private const string IMG_DIFF = "img_diff";

	private const string IMG_DIFF_BG = "img_diff_bg";

	private LImageBinderWrap<string> m_imgEnemy;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtDifficulty;

	private LTextMeshProUGUIBinderWrap<string> m_txtRecomendedLv;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LImageBinderWrap<string> m_imgDiff;

	private LImageBinderWrap<string> m_imgDiffBg;

	private const string GO_STAR_1 = "go_star_1";

	private const string GO_STAR_2 = "go_star_2";

	private const string GO_STAR_3 = "go_star_3";

	private const string GO_STAR_4 = "go_star_4";

	private const string GO_STAR_5 = "go_star_5";

	private const string IMG_ATTR_2 = "img_attr_2";

	private const string IMG_ATTR_1 = "img_attr_1";

	private const string MODULE_REC_ELEMENT = "moduleRecElement";

	private const string MODULE_COMMON_TIP = "moduleCommonTip";

	private RectTransform m_goStar1;

	private RectTransform m_goStar2;

	private RectTransform m_goStar3;

	private RectTransform m_goStar4;

	private RectTransform m_goStar5;

	private RectTransform m_imgAttr2;

	private RectTransform m_imgAttr1;

	private RectTransform m_moduleRecElement;

	private UIBinding m_moduleCommonTip;

	public override void Created()
	{
		if (options is NestEnemyDetailData data)
		{
			m_data = data;
		}
		m_SkillTable = AddComponent<TableComponent<CellEnemySkill>>();
		InitComponent();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
		if (m_data == null && m_data.LevelId == 0)
		{
			MJLog.LogError("敌人详情页传入数据为空", ELogModule.MultiNest);
			return;
		}
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_data.LevelId);
		if (data == null)
		{
			MJLog.LogError("未找到EnemyTable数据中 id = {0}的数据", m_data.LevelId, ELogModule.MultiNest);
		}
		else
		{
			RefreshView(data);
		}
	}

	private void RefreshView(TDNestcoopLevel data)
	{
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyID);
		if (data2 != null)
		{
			RefreshEnemyName(data2.name);
			RefreshDesc(data2.desc.ToString());
		}
		else
		{
			MJLog.LogError("未找到EnemyTable数据中 id = {0}的数据", data.enemyID, ELogModule.MultiNest);
		}
		m_ModuleElement.InitData(data.enemyID);
		SetLevelStar(data.starTier);
		string icon = data.enemyPic[0];
		RefreshEnemyHeadImg(icon);
		RefreshDifficulty(TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(data.difficulty).name2.value);
		RefreshDiffIcon(data.difficulty);
		RefreshRecommendedLv(data.recommendLv);
		RefreshEnemySkill(data);
	}

	private void RefreshEnemySkill(TDNestcoopLevel data)
	{
		if (data == null)
		{
			MJLog.LogError("传入的data不为空，请检查", ELogModule.MultiNest);
			return;
		}
		m_SkillDataList.Clear();
		foreach (int item2 in data.show_skill)
		{
			TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(item2, 1);
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(item2);
			if (skillLevel != null)
			{
				CellEnemySkillData item = new CellEnemySkillData
				{
					Name = data2.name,
					Description = skillLevel.skillDescribeDetail
				};
				m_SkillDataList.Add(item);
			}
			else
			{
				MJLog.LogError("未找到SkillTable数据中 id = {0}的数据", item2, ELogModule.MultiNest);
			}
		}
		if (m_SkillDataList != null)
		{
			LList skillList = m_SkillList;
			skillList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(skillList.onAddHandler, new Action<GameObject, int, bool>(OnSkillListAddCell));
			m_SkillList.totalCount = m_SkillDataList.Count;
			m_SkillList.ReloadData();
		}
	}

	private void OnSkillListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0)
		{
			m_SkillTable.Spawn(go, index)?.Init(m_SkillDataList.get_Item(index));
		}
	}

	private void RefreshDiffIcon(int diff)
	{
		string icon = m_DifficultyIconDict.get_Item(diff);
		RefreshDiff(icon);
		string icon2 = m_DifficultyBgDict.get_Item(diff);
		RefreshDiffBg(icon2);
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickClose:
			UIManager.Close<PageNestEnemyDetail>();
			break;
		case EModuleCommonTipEvent.ClickBg:
			UIManager.Close<PageNestEnemyDetail>();
			break;
		case EModuleCommonTipEvent.ClickConfirm:
		case EModuleCommonTipEvent.ClickCancel:
			break;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_goStar1 = bind.GetComponent<RectTransform>("go_star_1");
		m_goStar2 = bind.GetComponent<RectTransform>("go_star_2");
		m_goStar3 = bind.GetComponent<RectTransform>("go_star_3");
		m_goStar4 = bind.GetComponent<RectTransform>("go_star_4");
		m_goStar5 = bind.GetComponent<RectTransform>("go_star_5");
		m_imgAttr2 = bind.GetComponent<RectTransform>("img_attr_2");
		m_imgAttr1 = bind.GetComponent<RectTransform>("img_attr_1");
		m_moduleRecElement = bind.GetComponent<RectTransform>("moduleRecElement");
		m_moduleCommonTip = bind.GetComponent<UIBinding>("moduleCommonTip");
		m_imgEnemy = new LImageBinderWrap<string>("Img_Enemy", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("Txt_Name", bind);
		m_txtDifficulty = new LTextMeshProUGUIBinderWrap<string>("Txt_Difficulty", bind);
		m_txtRecomendedLv = new LTextMeshProUGUIBinderWrap<string>("Txt_Recomended_Lv", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("Txt_Desc", bind);
		m_imgDiff = new LImageBinderWrap<string>("img_diff", bind);
		m_imgDiffBg = new LImageBinderWrap<string>("img_diff_bg", bind);
	}

	private void InitComponent()
	{
		m_StarList.Clear();
		foreach (string starUIName in m_StarUINameList)
		{
			RectTransform component = bind.GetComponent<RectTransform>(starUIName);
			if (component == null)
			{
				MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", starUIName, ELogModule.MultiNest);
			}
			else
			{
				m_StarList.Add(component.gameObject);
			}
		}
		m_SkillList = bind.Get<LList>("List_Skills");
		if (m_SkillList == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "List_Skills", ELogModule.MultiNest);
		}
		m_ModuleElement = AddModule<ModuleElement, GameObject>(this, bind.GetComponent<RectTransform>("moduleRecElement")?.gameObject);
		m_ModuleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<UIBinding>("moduleCommonTip")?.gameObject);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("nestcoop_ui_reward_text_7");
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		m_ModuleCommonTip.InitModule(pageCommonTipParams);
	}

	private void SetLevelStar(int level)
	{
		if (level < 0 || level > m_StarList.Count)
		{
			MJLog.LogError("敌人详情界面 星级设置错误，level={0}", level, ELogModule.MultiNest);
			return;
		}
		for (int i = 0; i < m_StarList.Count; i++)
		{
			m_StarList.get_Item(i)?.SetActive(i < level);
		}
	}

	private void SetAttribute(List<string> attributes)
	{
		for (int i = 0; i < m_AttributeList.Count; i++)
		{
			if (i < attributes.Count)
			{
				m_AttributeList.get_Item(i).LoadSprite(attributes.get_Item(i));
				m_AttributeList.get_Item(i).gameObject.SetActive(value: true);
			}
			else
			{
				m_AttributeList.get_Item(i).gameObject.SetActive(value: false);
			}
		}
	}

	private void RefreshEnemyHeadImg(string icon)
	{
		LImage lImage = bind.Get<LImage>("Img_Enemy");
		if (lImage == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Img_Enemy", ELogModule.MultiNest);
		}
		else
		{
			lImage.LoadSprite(icon, isAtlas: false);
		}
	}

	private void RefreshEnemyName(LangString name)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Name");
		if (lTextMeshProUGUI == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Txt_Name", ELogModule.MultiNest);
		}
		else
		{
			lTextMeshProUGUI.SetLangString(name);
		}
	}

	private void RefreshDifficulty(LangString difficulty)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Difficulty");
		if (lTextMeshProUGUI == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Txt_Difficulty", ELogModule.MultiNest);
		}
		else
		{
			lTextMeshProUGUI.SetLangString(difficulty);
		}
	}

	private void RefreshDifficulty(string difficulty)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Difficulty");
		if (lTextMeshProUGUI == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Txt_Difficulty", ELogModule.MultiNest);
		}
		else
		{
			lTextMeshProUGUI.text = difficulty;
		}
	}

	private void RefreshDesc(string desc)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Desc");
		if (lTextMeshProUGUI == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Txt_Desc", ELogModule.MultiNest);
		}
		else
		{
			lTextMeshProUGUI.text = desc;
		}
	}

	private void RefreshDiff(string icon)
	{
		LImage lImage = bind.Get<LImage>("img_diff");
		if (lImage == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "img_diff", ELogModule.MultiNest);
		}
		else
		{
			lImage.LoadSprite(icon);
		}
	}

	private void RefreshDiffBg(string icon)
	{
		LImage lImage = bind.Get<LImage>("img_diff_bg");
		if (lImage == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "img_diff_bg", ELogModule.MultiNest);
		}
		else
		{
			lImage.LoadSprite(icon);
		}
	}

	private void RefreshRecommendedLv(int lv)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Recomended_Lv");
		if (lTextMeshProUGUI == null)
		{
			MJLog.LogError("PageNestEnemyDetail Prefab上找不到绑定组件 {0}", "Txt_Recomended_Lv", ELogModule.MultiNest);
		}
		else
		{
			lTextMeshProUGUI.text = StringTool.Format("<size=16>LV.</size>{0}", lv.ToString());
		}
	}
}
