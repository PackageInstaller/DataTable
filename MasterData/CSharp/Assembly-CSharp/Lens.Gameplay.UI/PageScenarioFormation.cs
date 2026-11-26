using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageScenarioFormation")]
public class PageScenarioFormation : Page, IEscSystem, IUISystem
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NUMBER = "txt_number";

	protected const string ATTR_1 = "attr_1";

	protected const string ATTR_2 = "attr_2";

	protected const string ATTR_3 = "attr_3";

	protected const string ATTR_4 = "attr_4";

	protected const string BTN_SKILL = "btn_skill";

	protected const string LIST_HERO = "list_hero";

	protected const string MODULE_PRE_SET = "module_preSet";

	protected const string MODULE_START = "module_start";

	protected const string GO_PRE_SET = "go_preSet";

	protected const string LIST_SKILLS = "list_skills";

	protected const string BTN_SKILLS = "btn_skills";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected UIBindingBinderWrap<CellScenarioFormationAttr> m_attr1;

	protected UIBindingBinderWrap<CellScenarioFormationAttr> m_attr2;

	protected UIBindingBinderWrap<CellScenarioFormationAttr> m_attr3;

	protected UIBindingBinderWrap<CellScenarioFormationAttr> m_attr4;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTeamName;

	protected LGridViewBinderModuleWrap<DungeonEntrustSetTroopCardItem> m_listHero;

	protected LButtonBinderWrap<UnityAction> m_modulePreSet;

	protected LButtonBinderWrap<UnityAction> m_moduleStart;

	protected GameObjectBinderWrapBool m_goPreSet;

	protected LGridViewBinderModuleWrap<CellScenarioSkillNode> m_listSkills;

	protected LButtonBinderWrap<UnityAction> m_btnSkills;

	private List<CellScenarioFormationAttr> m_attrList = new List<CellScenarioFormationAttr>(4);

	private List<ScenarioFormationAttrData> m_attrDataList = new List<ScenarioFormationAttrData>(4);

	private List<ScenarioFormationHeroData> m_heroDataList = new List<ScenarioFormationHeroData>(3);

	protected List<int> m_skills = new List<int>();

	private int m_curHeroIndex = -1;

	private bool m_isPetSelected;

	private bool _isEndless;

	private int _saveId;

	private Action<EntityHandle> m_onFormationEntityChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_attr1 = new UIBindingBinderWrap<CellScenarioFormationAttr>("attr_1", bind, this);
		m_attr2 = new UIBindingBinderWrap<CellScenarioFormationAttr>("attr_2", bind, this);
		m_attr3 = new UIBindingBinderWrap<CellScenarioFormationAttr>("attr_3", bind, this);
		m_attr4 = new UIBindingBinderWrap<CellScenarioFormationAttr>("attr_4", bind, this);
		m_listHero = new LGridViewBinderModuleWrap<DungeonEntrustSetTroopCardItem>("list_hero", bind, this);
		m_modulePreSet = new LButtonBinderWrap<UnityAction>("module_preSet", bind);
		m_moduleStart = new LButtonBinderWrap<UnityAction>("module_start", bind);
		m_goPreSet = new GameObjectBinderWrapBool("go_preSet", bind);
		m_listSkills = new LGridViewBinderModuleWrap<CellScenarioSkillNode>("list_skills", bind, this);
		m_btnSkills = new LButtonBinderWrap<UnityAction>("btn_skills", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_attr1.Dispose();
		m_attr2.Dispose();
		m_attr3.Dispose();
		m_attr4.Dispose();
		m_listHero.Dispose();
		m_listSkills.Dispose();
	}

	public override void Created()
	{
		m_modulePreSet.Add = OnClickPreSet;
		m_moduleStart.Add = OnClickStart;
		m_listHero.SetOnAddAction(OnHeroAddAction);
		m_listSkills.SetOnAddAction(OnSkillAddAction);
		m_btnSkills.Add = OnClickSkill;
		if (AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			_isEndless = true;
			_saveId = AzurWorld.scenarioManager.EndlessTrial.SaveId;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterFormationEntityEvents();
		RefreshPreSetState();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		UnregisterFormationEntityEvents();
		ClearData();
		base.OnClose();
		AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: true);
	}

	public override void Destroy()
	{
		UnregisterFormationEntityEvents();
		m_modulePreSet.Remove = OnClickPreSet;
		m_moduleStart.Remove = OnClickStart;
		base.Destroy();
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void InitData()
	{
		m_attrList.Clear();
		m_attrList.Add(m_attr1.Value);
		m_attrList.Add(m_attr2.Value);
		m_attrList.Add(m_attr3.Value);
		m_attrList.Add(m_attr4.Value);
		InitAttrDataList();
		InitHeroDataList();
	}

	private void ClearData()
	{
		m_attrList.Clear();
		m_attrDataList.Clear();
		m_heroDataList.Clear();
	}

	private void InitHeroDataList()
	{
		m_heroDataList.Clear();
		foreach (ulong posDatum in AzurWorld.formationMgr.GetFormation(8u).posData)
		{
			if (m_heroDataList.Count >= 3)
			{
				break;
			}
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(posDatum);
			ScenarioFormationHeroData item = new ScenarioFormationHeroData
			{
				heroGuid = posDatum,
				petGuid = (hero?.GetWearPet() ?? 0),
				isMainCtrl = (hero.configId == 199001 || hero.configId == 199002)
			};
			m_heroDataList.Add(item);
		}
	}

	private void RefreshView()
	{
		RefreshAttrList();
		int num = 0;
		num = ((!AzurWorld.scenarioManager.EndlessTrial.IsInTrial) ? AzurWorld.scenarioManager.RuntimeData.GetCurTrialID() : AzurWorld.scenarioManager.EndlessTrial.TrialId);
		string text = string.Empty;
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(num);
		if (data != null)
		{
			text = data.trialName.value;
		}
		RefreshName(text);
		RefreshSkillData();
		RefreshSkillView();
		string empty = string.Empty;
		RefreshTeamName(empty);
		string number = $"×{AzurWorld.scenarioManager.DataHelper.GetPointsRate(!_isEndless, _saveId) * 100f}%";
		SetNumber(number);
		m_listHero.Count = 3;
		RefreshPreSetState();
	}

	private void InitAttrDataList()
	{
		m_attrDataList.Clear();
		TDGameEventsCulAttrTable instance = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance();
		int num = (_isEndless ? AzurWorld.scenarioManager.GlobalData.CurSelectionID : AzurWorld.scenarioManager.RuntimeData.ActivityID);
		Dictionary<int, int> dictionary = null;
		ScenarioEndlessTrialData data = AzurWorld.scenarioManager.EndlessTrial.Data;
		if (_isEndless)
		{
			if (data.ScenarioSaves.TryGetValue(num, out var value) && value.ArchiveDic.TryGetValue(_saveId, out var value2))
			{
				dictionary = new Dictionary<int, int>();
				foreach (var (key, trainEndlessAttrSave2) in value2.AttributeDic)
				{
					dictionary.set_Item(key, trainEndlessAttrSave2.Value);
				}
			}
		}
		else
		{
			dictionary = AzurWorld.scenarioManager.RuntimeData.attributeValue;
		}
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item2 in instance)
		{
			if (item2.Value.systemId == num)
			{
				int key2 = item2.Key;
				TDGameEventsCulAttr value3 = item2.Value;
				ScenarioFormationAttrData item = new ScenarioFormationAttrData
				{
					attrId = key2
				};
				if (value3.icon != null && value3.icon.Length > 1)
				{
					item.attrIcon = value3.icon[1];
				}
				item.attrName = value3.name.value;
				if (dictionary != null && dictionary.TryGetValue(key2, out var value4))
				{
					item.attrValue = value4;
				}
				else
				{
					item.attrValue = 0;
				}
				m_attrDataList.Add(item);
			}
		}
	}

	private void RefreshAttrList()
	{
		if (m_attrDataList == null || m_attrDataList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_attrList.Count && i < m_attrDataList.Count; i++)
		{
			if (m_attrList.get_Item(i) != null)
			{
				ScenarioFormationAttrData scenarioFormationAttrData = m_attrDataList.get_Item(i);
				m_attrList.get_Item(i).RefreshAttr(scenarioFormationAttrData.attrIcon, scenarioFormationAttrData.attrName, scenarioFormationAttrData.attrValue.ToString());
			}
		}
	}

	private void RefreshSkillData()
	{
		m_skills.Clear();
		if (_isEndless)
		{
			int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
			ScenarioCondition conditionChecker = AzurWorld.scenarioManager.ConditionChecker;
			{
				foreach (KeyValuePair<int, TDGameEventsCulSkillTree> item in TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetInstance())
				{
					if (item.Value.systemId == curSelectionID)
					{
						int skillnode = item.Value.skillnode;
						TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(skillnode);
						if (!(data == null) && conditionChecker.CheckWithSaveData(curSelectionID, _saveId, data.condition) && conditionChecker.CheckSkillUnlockCondition(skillnode, curSelectionID, _saveId))
						{
							m_skills.Add(skillnode);
						}
					}
				}
				return;
			}
		}
		foreach (KeyValuePair<int, bool> item2 in AzurWorld.scenarioManager.RuntimeData.skillTree.skillStatus)
		{
			if (item2.Value)
			{
				m_skills.Add(item2.Key);
			}
		}
	}

	protected virtual void RefreshSkillView()
	{
		m_listSkills.Count = m_skills.Count;
	}

	private void OnClickPreSet()
	{
		if (!IsSelectedPreviewTargetReady())
		{
			return;
		}
		if (m_isPetSelected)
		{
			OpenPetPreview();
			return;
		}
		AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: false);
		if (EntityManager.GetAliveEntityByUUID(m_heroDataList.get_Item(m_curHeroIndex).heroGuid)?.GetEntity<AliveEntity>() != null)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set(1, m_heroDataList.get_Item(m_curHeroIndex).heroGuid);
			luaOptions.table.Set("heroIdList", luaTable);
			luaOptions.table.Set("pageType", 2);
			luaOptions.table.Set("showCurrentProperty", value: true);
			UIManager.Open("pageHero", luaOptions);
		}
	}

	private void OnClickStart()
	{
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCTrialGo);
		UIManager.Close(name);
	}

	protected virtual void OnClickSkill()
	{
		if (AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			PageScenarioSkillTreeOptions pageScenarioSkillTreeOptions = ClassManager.Get<PageScenarioSkillTreeOptions>();
			pageScenarioSkillTreeOptions.SaveId = AzurWorld.scenarioManager.EndlessTrial.SaveId;
			pageScenarioSkillTreeOptions.ActivityId = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
			UIManager.Open<PageScenarioSkillTree>(pageScenarioSkillTreeOptions);
		}
		else
		{
			UIManager.Open<PageScenarioSkillTree>();
		}
	}

	private void OnClickHero(DungeonEntrustSetTroopCardItem cell)
	{
		bool flag = !m_isPetSelected && m_curHeroIndex == cell.GetIndex();
		int curHeroIndex = m_curHeroIndex;
		m_curHeroIndex = cell.GetIndex();
		foreach (KeyValuePair<GameObject, DungeonEntrustSetTroopCardItem> cell2 in m_listHero.GetCells())
		{
			if (cell2.Value.GetIndex() == curHeroIndex)
			{
				cell2.Value.Info.IsSelect = false;
				cell2.Value.Info.IsSelectPet = false;
				cell2.Value.RefreshSelect();
				break;
			}
		}
		m_isPetSelected = false;
		cell.Info.IsSelect = true;
		cell.Info.IsSelectPet = false;
		cell.RefreshSelect();
		RefreshPreSetState();
		if (flag && InputManager.IsEnableGamePad)
		{
			OnClickPreSet();
		}
	}

	private void OnClickPet(DungeonEntrustSetTroopCardItem cell)
	{
		bool flag = m_isPetSelected && m_curHeroIndex == cell.GetIndex();
		int curHeroIndex = m_curHeroIndex;
		m_curHeroIndex = cell.GetIndex();
		foreach (KeyValuePair<GameObject, DungeonEntrustSetTroopCardItem> cell2 in m_listHero.GetCells())
		{
			if (cell2.Value.GetIndex() == curHeroIndex)
			{
				cell2.Value.Info.IsSelect = false;
				cell2.Value.Info.IsSelectPet = false;
				cell2.Value.RefreshSelect();
				break;
			}
		}
		m_isPetSelected = true;
		cell.Info.IsSelect = false;
		cell.Info.IsSelectPet = true;
		cell.RefreshSelect();
		RefreshPreSetState();
		if (flag && InputManager.IsEnableGamePad)
		{
			OnClickPreSet();
		}
	}

	private void RegisterFormationEntityEvents()
	{
		if (m_onFormationEntityChanged == null)
		{
			m_onFormationEntityChanged = OnFormationEntityChanged;
			EntityManager.entityBirthHandler.Add(m_onFormationEntityChanged);
			EntityManager.entityOnRemoveHandler.Add(m_onFormationEntityChanged);
		}
	}

	private void UnregisterFormationEntityEvents()
	{
		if (m_onFormationEntityChanged != null)
		{
			EntityManager.entityBirthHandler.Remove(m_onFormationEntityChanged);
			EntityManager.entityOnRemoveHandler.Remove(m_onFormationEntityChanged);
			m_onFormationEntityChanged = null;
		}
	}

	private void OnFormationEntityChanged(EntityHandle entity)
	{
		RefreshPreSetState();
	}

	private void RefreshPreSetState()
	{
		bool flag = HasSelectedPreviewTarget();
		SetPreSetVisible(flag);
		SetPreSetInteractable(flag && IsSelectedPreviewTargetReady());
	}

	private bool IsSelectedPreviewTargetReady()
	{
		if (!HasSelectedPreviewTarget())
		{
			return false;
		}
		if (m_isPetSelected)
		{
			return true;
		}
		return EntityManager.GetAliveEntityByUUID(m_heroDataList.get_Item(m_curHeroIndex).heroGuid)?.GetEntity<AliveEntity>() != null;
	}

	private bool HasSelectedPreviewTarget()
	{
		if (m_curHeroIndex < 0 || m_curHeroIndex >= m_heroDataList.Count)
		{
			return false;
		}
		ScenarioFormationHeroData scenarioFormationHeroData = m_heroDataList.get_Item(m_curHeroIndex);
		if (!m_isPetSelected)
		{
			return scenarioFormationHeroData.heroGuid != 0;
		}
		return scenarioFormationHeroData.petGuid != 0;
	}

	private void OpenPetPreview()
	{
		if (HasSelectedPreviewTarget())
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("isTrail", value: true);
			luaTable.Set("defaultPetGuid", m_heroDataList.get_Item(m_curHeroIndex).petGuid);
			UIManager.Open("pagePetBox", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
	}

	private void OnHeroAddAction(GameObject obj, int index, bool flag, DungeonEntrustSetTroopCardItem cell)
	{
		if (index >= m_heroDataList.Count)
		{
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo = new DungeonEntrustSetTroop.HeroCardInfo();
			heroCardInfo.HeoroGuid = 0uL;
			heroCardInfo.PetGuid = 0uL;
			cell.SetData(heroCardInfo, null, null, index);
		}
		else
		{
			DungeonEntrustSetTroop.HeroCardInfo heroCardInfo2 = new DungeonEntrustSetTroop.HeroCardInfo();
			heroCardInfo2.HeoroGuid = m_heroDataList.get_Item(index).heroGuid;
			heroCardInfo2.PetGuid = m_heroDataList.get_Item(index).petGuid;
			heroCardInfo2.IsMainCtrl = m_heroDataList.get_Item(index).isMainCtrl;
			cell.SetData(heroCardInfo2, OnClickHero, OnClickPet, index);
		}
	}

	private void OnSkillAddAction(GameObject obj, int index, bool flag, CellScenarioSkillNode cell)
	{
		if (index < m_skills.Count && index >= 0)
		{
			cell.SetSkill(m_skills.get_Item(index));
			cell.SetToggleInteractable(isInteractable: false);
			cell.RefreshSkillVisual(obtained: true, unlocked: true);
		}
	}

	private void RefreshName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			m_txtName.Value = name;
		}
	}

	private void SetNumber(string number)
	{
		if (!string.IsNullOrEmpty(name))
		{
			m_txtNumber.Value = number;
		}
	}

	private void RefreshTeamName(string teamName)
	{
		if (!string.IsNullOrEmpty(teamName))
		{
			m_txtTeamName.Value = teamName;
		}
	}

	private void SetPreSetVisible(bool isShow)
	{
		m_goPreSet.Value = isShow;
	}

	private void SetPreSetInteractable(bool interactable)
	{
		if (m_modulePreSet.bindData.obj is LButton lButton && lButton.interactable != interactable)
		{
			lButton.interactable = interactable;
		}
	}
}
