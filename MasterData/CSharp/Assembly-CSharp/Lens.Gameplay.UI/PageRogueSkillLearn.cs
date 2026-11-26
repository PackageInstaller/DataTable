using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueSkillLearn")]
public class PageRogueSkillLearn : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string BTN_ROOT_SKILL = "btn_rootSkill";

	private const string IMG_ICON_ROOT = "img_iconRoot";

	private const string GO_MAIN_LOCK = "go_mainLock";

	private const string IMG_ACTIVE = "img_active";

	private const string GO_SKILL_POINT = "go_skillPoint";

	private const string IMG_SKILL_POINT = "img_skillPoint";

	private const string TXT_SKILL_POINT = "txt_skillPoint";

	private const string COLOR_CURRENCY = "color_currency";

	private const string LINES = "lines";

	private const string POINTS = "points";

	private const string MODULE_ROGUE_SKILL_LEARN = "moduleRogueSkillLearn";

	private const string POS_ROOT = "pos_root";

	private const string BTN_RESET_SKILL = "btn_resetSkill";

	private LButtonBinderWrap<UnityAction> m_btnRootSkill;

	private LImageBinderWrap<string> m_imgIconRoot;

	private GameObjectBinderWrapBool m_goMainLock;

	private GameObjectBinderWrapBool m_imgActive;

	private GameObjectBinderWrapBool m_goSkillPoint;

	private LImageBinderWrap<string> m_imgSkillPoint;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillPoint;

	private LTextMeshProUGUIBinderWrapColor m_colorCurrency;

	private LListBinderModuleWrap<CellRogueSkillLine> m_lines;

	private LListBinderModuleWrap<CellRogueSkillPoint> m_points;

	private UIBindingBinderWrap<ModuleRogueSkillLearn> m_moduleRogueSkillLearn;

	private RectTransformBinderWrapVector2 m_posRoot;

	private LButtonBinderWrap<UnityAction> m_btnResetSkill;

	private const string ROOT = "root";

	private RectTransform m_root;

	private int m_curSelectedSkillId;

	private Dictionary<int, Vector3> m_skillPointsPos = new Dictionary<int, Vector3>();

	private RogueSkillData m_skillData => AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
		m_btnRootSkill = new LButtonBinderWrap<UnityAction>("btn_rootSkill", bind);
		m_imgIconRoot = new LImageBinderWrap<string>("img_iconRoot", bind);
		m_goMainLock = new GameObjectBinderWrapBool("go_mainLock", bind);
		m_imgActive = new GameObjectBinderWrapBool("img_active", bind);
		m_goSkillPoint = new GameObjectBinderWrapBool("go_skillPoint", bind);
		m_imgSkillPoint = new LImageBinderWrap<string>("img_skillPoint", bind);
		m_txtSkillPoint = new LTextMeshProUGUIBinderWrap<string>("txt_skillPoint", bind);
		m_colorCurrency = new LTextMeshProUGUIBinderWrapColor("color_currency", bind);
		m_lines = new LListBinderModuleWrap<CellRogueSkillLine>("lines", bind, this);
		m_points = new LListBinderModuleWrap<CellRogueSkillPoint>("points", bind, this);
		m_moduleRogueSkillLearn = new UIBindingBinderWrap<ModuleRogueSkillLearn>("moduleRogueSkillLearn", bind, this);
		m_posRoot = new RectTransformBinderWrapVector2("pos_root", bind);
		m_btnResetSkill = new LButtonBinderWrap<UnityAction>("btn_resetSkill", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_lines.Dispose();
		m_points.Dispose();
		m_moduleRogueSkillLearn.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_curSelectedSkillId = 0;
		RegisterEvents();
		RefreshUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
	}

	private void RegisterEvents()
	{
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueSkillRefresh, OnSkillChanged);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueSkillRefresh, OnSkillChanged);
	}

	private void InitFields()
	{
	}

	private void InitUIEvents()
	{
		m_points.SetOnAddAction(OnSpawnPointCell);
		m_lines.SetOnAddAction(OnSpawnLineCell);
		m_btnResetSkill.Add = ResetSkills;
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshUI()
	{
		ResetPos();
		RefreshSkillPointShow();
		RefreshSkillLineShow();
		RefreshSkillActivePoint();
		RefreshSkillPointSelected();
	}

	private void ResetPos()
	{
		m_posRoot.Value = Vector2.zero;
	}

	private void OnSkillChanged(ERogueEvent id, VarList args)
	{
		RefreshSkillPointShow();
		RefreshSkillLineState();
		RefreshSkillActivePoint();
	}

	private void RefreshSkillPointShow()
	{
		Dictionary<int, RogueSkill> skills = m_skillData.Skills;
		if (skills != null && skills.Count != 0)
		{
			m_points.Count = skills.Count;
		}
	}

	private void OnSpawnPointCell(GameObject go, int index, bool isAnim, CellRogueSkillPoint cell)
	{
		RogueSkill skill = m_skillData.SkillList.get_Item(index);
		CellRogueSkillPointOptions cellRogueSkillPointOptions = new CellRogueSkillPointOptions();
		cellRogueSkillPointOptions.skill = skill;
		cellRogueSkillPointOptions.centerPosition = m_root.anchoredPosition;
		cellRogueSkillPointOptions.clickSkill = OnClickSkillPoint;
		cell.RefreshByData(cellRogueSkillPointOptions);
	}

	private void OnSpawnLineCell(GameObject go, int index, bool isAnim, CellRogueSkillLine cell)
	{
		RogueSkillLine rogueSkillLine = m_skillData.SkillLinesList.get_Item(index);
		CellRogueSkillLineOptions cellRogueSkillLineOptions = new CellRogueSkillLineOptions();
		int skillIdA = rogueSkillLine.skillIdA;
		int skillIdB = rogueSkillLine.skillIdB;
		cellRogueSkillLineOptions.skillAPos = (m_skillPointsPos.ContainsKey(skillIdA) ? m_skillPointsPos.get_Item(skillIdA) : Vector3.zero);
		cellRogueSkillLineOptions.skillBPos = (m_skillPointsPos.ContainsKey(skillIdB) ? m_skillPointsPos.get_Item(skillIdB) : Vector3.zero);
		cellRogueSkillLineOptions.centerPos = m_root.position;
		cellRogueSkillLineOptions.skillLine = rogueSkillLine;
		cell.RefreshByData(cellRogueSkillLineOptions);
	}

	private void RefreshSkillLineShow()
	{
		m_skillPointsPos.Clear();
		Dictionary<GameObject, CellRogueSkillPoint>.ValueCollection values = m_points.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellRogueSkillPoint item in values)
		{
			RogueSkill rogueSkill = item.RogueSkill;
			Vector3 skillPos = item.SkillPos;
			m_skillPointsPos.set_Item(rogueSkill.cfg.id, skillPos);
		}
		m_lines.Count = m_skillData.SkillLines.Count;
	}

	private void RefreshSkillLineState()
	{
		Dictionary<GameObject, CellRogueSkillLine>.ValueCollection values = m_lines.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellRogueSkillLine item in values)
		{
			item.RefreshLineState();
		}
	}

	private void OnClickSkillPoint(RogueSkill skill)
	{
		if (skill.cfg.type != 0 && (m_curSelectedSkillId != skill.cfg.id || !m_moduleRogueSkillLearn.Value.gameObject.activeSelf))
		{
			m_curSelectedSkillId = skill.cfg.id;
			if (!m_moduleRogueSkillLearn.Value.gameObject.activeSelf)
			{
				m_moduleRogueSkillLearn.Value.SetActive(isActive: true);
			}
			ModuleRogueSkillLearnParams moduleRogueSkillLearnParams = new ModuleRogueSkillLearnParams();
			moduleRogueSkillLearnParams.skillData = skill;
			moduleRogueSkillLearnParams.onCloseCallback = ResetSelect;
			m_moduleRogueSkillLearn.Value.RefreshByData(moduleRogueSkillLearnParams);
			RefreshSkillPointSelected();
		}
	}

	private void ResetSelect()
	{
		m_curSelectedSkillId = 0;
		RefreshSkillPointSelected();
	}

	private void RefreshSkillPointSelected()
	{
		Dictionary<GameObject, CellRogueSkillPoint>.ValueCollection values = m_points.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellRogueSkillPoint item in values)
		{
			item.RefreshSelected(m_curSelectedSkillId);
		}
	}

	private void OnActiveSkillRefresh()
	{
	}

	private void RefreshSkillActivePoint()
	{
		int curUnlockedSkillCount = m_skillData.GetCurUnlockedSkillCount();
		int allSkillCount = m_skillData.GetAllSkillCount();
		string value = TDWordsTable.GetValue("ui_rogue_skill_total_num");
		if (!string.IsNullOrEmpty(value))
		{
			m_txtSkillPoint.Value = string.Format(value, curUnlockedSkillCount, allSkillCount);
		}
	}

	private void ResetSkills()
	{
		if (m_skillData.GetCurUnlockedSkillCount() <= 0)
		{
			string value = TDWordsTable.GetValue("ui_rogue_skill_reset_unable");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
		}
		else
		{
			UIManager.Open<PageRogueSkillUpTips>();
		}
	}
}
