using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageCreateTestBattle")]
public class PageCreateTestBattle : Page, IEscSystem, IUISystem
{
	private enum PageType
	{
		Enemy = 1,
		Save,
		Load
	}

	private const string SCROLL_ENEMY = "scrollEnemy";

	private const string SCROLL_PLAN = "scrollPlan";

	private const string SCROLL_CHOICE_ENEMY = "scrollChoiceEnemy";

	private const string INPUT_ENEMY_ID = "input_enemyId";

	private const string INPUT_LV = "input_lv";

	private const string INPUT_CHOICE_LV = "input_choice_lv";

	private const string INPUT_SEARCH = "input_search";

	private const string INPUT_WAVE_COUNT = "input_waveCount";

	private const string INPUT_DIFFICULT_ID = "input_difficultId";

	private const string INPUT_SUB_WAVE = "input_subWave";

	private const string TOGGLE_AUTO_FIGHT = "toggle_autoFight";

	private const string TOGGLE_NO_TEAM = "toggle_noTeam";

	private const string TOGGLE_RANDOM_WAVE = "toggle_randomWave";

	private const string TOGGLE_USE_CONFIG = "toggle_useConfig";

	private const string TOGGLE_FIXED_WAVE = "toggle_fixedWave";

	private const string TOGGLE_USE_FORMATION = "toggle_use_formation";

	private const string TOGGLE_DPS_RECORD = "toggle_dps_record";

	private const string TOGGLE_USE_ENEMY_PACK = "toggle_use_enemy_pack";

	private const string TOGGLE_LEVEL_PRESSURE = "toggle_level_pressure";

	private const string SCROLL_WAVE = "scrollWave";

	private const string SCROLL_SUB_WAVE = "scrollSubWave";

	private const string GO_ENEMY = "goEnemy";

	private const string GO_PLAN = "goPlan";

	private const string GO_USE_CONFIG = "go_useConfig";

	private const string GO_SUB_WAVE = "go_subWave";

	private const string GO_USE_FORMATION = "go_use_formation";

	private const string GO_USE_ENEMY_PACK = "go_use_enemy_pack";

	private const string BTN_NOW_BATTLE = "btn_nowButton";

	private const string BTN_SAVE = "btn_save";

	private const string BTN_LOAD = "btn_load";

	private const string BTN_CLOSE = "btn_close";

	private const string BTN_ADD = "btn_add";

	private const string BTN_delW = "btn_delw";

	private const string BTN_dels = "btn_dels";

	private PageType m_type;

	private int m_curSelectWave = 1;

	private int m_curSelectSubWave = 1;

	private bool m_autoFight;

	private bool m_noTeam;

	private bool m_randomWave;

	private bool m_useConfig;

	private bool m_fixedWave;

	private bool m_useFormation;

	private bool m_dpsRecord;

	private bool m_ignoreLevelPressure;

	private bool m_useEnemyPack;

	private LButton m_BtnClose;

	private LButton m_BtnNowBattle;

	private LButton m_BtnSave;

	private LButton m_BtnLoad;

	private LButton m_BtnAdd;

	private LButton m_BtnDelW;

	private LButton m_BtnDelS;

	private LList m_scrollEnemy;

	private LList m_scrollPlan;

	private LList m_scrollChoiceEnemy;

	private LList m_scrollWave;

	private LList m_scrollSubWave;

	private LInputField m_inputEnemyId;

	private LInputField m_inputLv;

	private LInputField m_inputChoiceLv;

	private LInputField m_searchField;

	private LInputField m_inputWaveCount;

	private LInputField m_inputDifficultId;

	private LInputField m_inputSubWave;

	private LToggle m_toggleAutoFight;

	private LToggle m_toggleNoTeam;

	private LToggle m_toggleRandomWave;

	private LToggle m_toggleUseConfig;

	private LToggle m_toggleFixedWave;

	private LToggle m_toggleUseFormation;

	private LToggle m_toggleDpsRecord;

	private LToggle m_toggleUseEnemyPack;

	private LToggle m_toggleIgnoreLevelPressure;

	private GameObject m_goEnemy;

	private GameObject m_goPlan;

	private GameObject m_goUseConfig;

	private GameObject m_goSubWave;

	private GameObject m_goUseFormation;

	private List<CellItemInfo> m_planlist = new List<CellItemInfo>();

	private List<CellItemInfo> m_enemyChoiceList = new List<CellItemInfo>();

	private List<List<int>> m_waveList = new List<List<int>>();

	private List<CellItemInfo> m_enemyList = new List<CellItemInfo>();

	private List<CellItemInfo> waveDataList = new List<CellItemInfo>();

	private List<CellItemInfo> subWaveDataList = new List<CellItemInfo>();

	public override void Created()
	{
		BindComponents();
		InitializeWaveList();
	}

	private void BindComponents()
	{
		m_BtnClose = bind.GetComponent<LButton>("btn_close");
		m_BtnNowBattle = bind.GetComponent<LButton>("btn_nowButton");
		m_BtnSave = bind.GetComponent<LButton>("btn_save");
		m_BtnLoad = bind.GetComponent<LButton>("btn_load");
		m_BtnAdd = bind.GetComponent<LButton>("btn_add");
		m_BtnDelW = bind.GetComponent<LButton>("btn_delw");
		m_BtnDelS = bind.GetComponent<LButton>("btn_dels");
		m_BtnClose.onClick.AddListener(OnEsc);
		m_BtnNowBattle.onClick.AddListener(OnClickNowBattle);
		m_BtnSave.onClick.AddListener(OnClickSaveConfig);
		m_BtnLoad.onClick.AddListener(OnClickLoadConfig);
		m_BtnAdd.onClick.AddListener(OnClickAdd);
		m_BtnDelW.onClick.AddListener(OnClickDelWave);
		m_BtnDelS.onClick.AddListener(OnClickDelSubWave);
		m_scrollEnemy = bind.GetComponent<LList>("scrollEnemy");
		m_scrollPlan = bind.GetComponent<LList>("scrollPlan");
		m_scrollChoiceEnemy = bind.GetComponent<LList>("scrollChoiceEnemy");
		m_scrollWave = bind.GetComponent<LList>("scrollWave");
		m_scrollSubWave = bind.GetComponent<LList>("scrollSubWave");
		m_inputEnemyId = bind.GetComponent<LInputField>("input_enemyId");
		m_inputLv = bind.GetComponent<LInputField>("input_lv");
		m_inputChoiceLv = bind.GetComponent<LInputField>("input_choice_lv");
		m_searchField = bind.GetComponent<LInputField>("input_search");
		m_inputWaveCount = bind.GetComponent<LInputField>("input_waveCount");
		m_inputDifficultId = bind.GetComponent<LInputField>("input_difficultId");
		m_inputSubWave = bind.GetComponent<LInputField>("input_subWave");
		m_toggleAutoFight = bind.GetComponent<LToggle>("toggle_autoFight");
		m_toggleNoTeam = bind.GetComponent<LToggle>("toggle_noTeam");
		m_toggleRandomWave = bind.GetComponent<LToggle>("toggle_randomWave");
		m_toggleUseConfig = bind.GetComponent<LToggle>("toggle_useConfig");
		m_toggleFixedWave = bind.GetComponent<LToggle>("toggle_fixedWave");
		m_toggleUseFormation = bind.GetComponent<LToggle>("toggle_use_formation");
		m_toggleDpsRecord = bind.GetComponent<LToggle>("toggle_dps_record");
		m_toggleUseEnemyPack = bind.GetComponent<LToggle>("toggle_use_enemy_pack");
		m_toggleIgnoreLevelPressure = bind.GetComponent<LToggle>("toggle_level_pressure");
		m_goEnemy = bind.GetComponent<RectTransform>("goEnemy").gameObject;
		m_goPlan = bind.GetComponent<RectTransform>("goPlan").gameObject;
		m_goUseConfig = bind.GetComponent<RectTransform>("go_useConfig").gameObject;
		m_goSubWave = bind.GetComponent<RectTransform>("go_subWave").gameObject;
		m_goUseFormation = bind.GetComponent<RectTransform>("go_use_formation").gameObject;
		m_BtnClose.onClick.AddListener(OnEsc);
		m_toggleAutoFight.onValueChanged.AddListener(OnToggleAutoFight);
		m_toggleNoTeam.onValueChanged.AddListener(OnToggleNoTeam);
		m_toggleRandomWave.onValueChanged.AddListener(OnToggleRandomWave);
		m_toggleUseConfig.onValueChanged.AddListener(OnToggleUseConfig);
		m_toggleFixedWave.onValueChanged.AddListener(OnToggleFixedWave);
		m_toggleUseFormation.onValueChanged.AddListener(OnToggleUseFormation);
		m_toggleDpsRecord.onValueChanged.AddListener(OnToggleDpsRecord);
		m_toggleUseEnemyPack.onValueChanged.AddListener(OnToggleUseEnemyPack);
		m_toggleIgnoreLevelPressure.onValueChanged.AddListener(OnToggleIgnoreLevelPressure);
		m_searchField.onValueChanged.AddListener(OnSearchValueChanged);
		LList scrollEnemy = m_scrollEnemy;
		scrollEnemy.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollEnemy.onAddHandler, new Action<GameObject, int, bool>(OnEnemyItemAdd));
		LList scrollPlan = m_scrollPlan;
		scrollPlan.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollPlan.onAddHandler, new Action<GameObject, int, bool>(OnPlanItemAdd));
		LList scrollChoiceEnemy = m_scrollChoiceEnemy;
		scrollChoiceEnemy.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollChoiceEnemy.onAddHandler, new Action<GameObject, int, bool>(OnChoiceEnemyItemAdd));
		LList scrollWave = m_scrollWave;
		scrollWave.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollWave.onAddHandler, new Action<GameObject, int, bool>(OnWaveItemAdd));
		LList scrollSubWave = m_scrollSubWave;
		scrollSubWave.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollSubWave.onAddHandler, new Action<GameObject, int, bool>(OnSubWaveItemAdd));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_inputChoiceLv.text = "1";
		RefreshConfigPack();
		RefreshType(PageType.Enemy);
		m_toggleUseEnemyPack.isOn = m_useEnemyPack;
		RefreshEnemyChoiceList("");
		RefreshWaveList();
		RefreshSubWaveList();
	}

	public override void OnClose()
	{
		m_BtnClose?.onClick.RemoveListener(OnEsc);
		m_toggleAutoFight?.onValueChanged.RemoveListener(OnToggleAutoFight);
		m_toggleNoTeam?.onValueChanged.RemoveListener(OnToggleNoTeam);
		m_toggleRandomWave?.onValueChanged.RemoveListener(OnToggleRandomWave);
		m_toggleUseConfig?.onValueChanged.RemoveListener(OnToggleUseConfig);
		m_toggleFixedWave?.onValueChanged.RemoveListener(OnToggleFixedWave);
		m_toggleUseFormation?.onValueChanged.RemoveListener(OnToggleUseFormation);
		m_toggleDpsRecord?.onValueChanged.RemoveListener(OnToggleDpsRecord);
		m_toggleUseEnemyPack?.onValueChanged.RemoveListener(OnToggleUseEnemyPack);
		m_toggleIgnoreLevelPressure?.onValueChanged.RemoveListener(OnToggleIgnoreLevelPressure);
		m_searchField?.onValueChanged.RemoveListener(OnSearchValueChanged);
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void InitializeWaveList()
	{
		Dictionary<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>> enemyDicByWave = BattleSimulatorManager.instance.battleEnemy.GetEnemyDicByWave();
		if (enemyDicByWave.Count > 0)
		{
			m_waveList.Clear();
			for (int i = 0; i < enemyDicByWave.Count; i++)
			{
				List<int> list = new List<int>();
				if (enemyDicByWave.ContainsKey(i))
				{
					for (int j = 0; j < enemyDicByWave.get_Item(i).Count; j++)
					{
						list.Add(j);
					}
				}
				list.Add(list.Count + 1);
				m_waveList.Add(list);
			}
			m_waveList.Add(new List<int> { 1, 2 });
		}
		else
		{
			m_waveList = new List<List<int>>
			{
				new List<int> { 1, 2 },
				new List<int> { 1, 2 }
			};
		}
	}

	private void RefreshConfigPack()
	{
		m_toggleAutoFight.isOn = BattleSimulatorManager.instance.isAutoFight;
		m_autoFight = m_toggleAutoFight.isOn;
		m_toggleRandomWave.isOn = BattleSimulatorManager.instance.isRandomWave;
		m_randomWave = m_toggleRandomWave.isOn;
		m_toggleUseConfig.isOn = BattleSimulatorManager.instance.useConfigWave;
		m_useConfig = m_toggleUseConfig.isOn;
		m_goUseConfig.SetActive(m_useConfig);
		m_goSubWave.SetActive(m_useConfig);
		m_goUseFormation.SetActive(m_useConfig);
		m_toggleFixedWave.isOn = BattleSimulatorManager.instance.fixedWave;
		m_fixedWave = m_toggleFixedWave.isOn;
		m_toggleUseFormation.isOn = BattleSimulatorManager.instance.useFormation;
		m_useFormation = m_toggleUseFormation.isOn;
		m_toggleDpsRecord.isOn = BattleSimulatorManager.instance.dpsRecord;
		m_dpsRecord = m_toggleDpsRecord.isOn;
		m_ignoreLevelPressure = m_toggleIgnoreLevelPressure.isOn;
		m_toggleUseEnemyPack.isOn = m_useEnemyPack;
		m_inputWaveCount.text = BattleSimulatorManager.instance.waveCount.ToString();
		m_inputDifficultId.text = BattleSimulatorManager.instance.startWave.ToString();
		m_inputSubWave.text = BattleSimulatorManager.instance.startSubWave.ToString();
	}

	private void RefreshEnemyChoiceList(string search)
	{
		m_enemyChoiceList.Clear();
		if (m_useEnemyPack)
		{
			foreach (KeyValuePair<int, TDEnemyPack> item in TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance())
			{
				TDEnemyPack value = item.Value;
				TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(value.enemyId);
				if (data != null && data.isUsable == 1)
				{
					string text = $"{value.id} - [Pack]{data.name.value}(EnemyID:{value.enemyId})";
					if (string.IsNullOrEmpty(search) || text.Contains(search))
					{
						m_enemyChoiceList.Add(new CellItemInfo
						{
							id = value.id,
							name = text
						});
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, TDEnemy> item2 in TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance())
			{
				TDEnemy value2 = item2.Value;
				if (value2.isUsable == 1)
				{
					string text2 = $"{value2.id} - {value2.name.value}";
					if (string.IsNullOrEmpty(search) || text2.Contains(search))
					{
						m_enemyChoiceList.Add(new CellItemInfo
						{
							id = value2.id,
							name = text2
						});
					}
				}
			}
		}
		m_scrollChoiceEnemy.totalCount = m_enemyChoiceList.Count;
		m_scrollChoiceEnemy.ReloadData(isReload: true);
	}

	private void RefreshType(PageType type)
	{
		m_type = type;
		m_goEnemy.SetActive(m_type == PageType.Enemy);
		m_goPlan.SetActive(m_type != PageType.Enemy);
		if (m_type == PageType.Enemy)
		{
			RefreshEnemyList();
		}
		else
		{
			RefreshPlanList();
		}
	}

	private void RefreshPlanList()
	{
		m_planlist.Clear();
		for (int i = 1; i <= 5; i++)
		{
			m_planlist.Add(new CellItemInfo
			{
				id = i,
				name = ((m_type == PageType.Save) ? TDWordsTable.GetValue("residual_code_pagecreatetestbattle_01") : "读取") + "配置" + i
			});
		}
		m_scrollPlan.totalCount = m_planlist.Count;
		m_scrollPlan.ReloadData(isReload: true);
	}

	private void RefreshEnemyList()
	{
		m_enemyList.Clear();
		Dictionary<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>> enemyDicByWave = BattleSimulatorManager.instance.battleEnemy.GetEnemyDicByWave();
		if (enemyDicByWave.ContainsKey(m_curSelectWave) && enemyDicByWave.get_Item(m_curSelectWave).ContainsKey(m_curSelectSubWave))
		{
			foreach (KeyValuePair<int, BattleEnemyItem> item in enemyDicByWave.get_Item(m_curSelectWave).get_Item(m_curSelectSubWave))
			{
				BattleEnemyItem value = item.Value;
				string text;
				if (value.enemyPackId != 0)
				{
					TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(value.enemyPackId);
					TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(value.enemyId);
					text = ((!(data != null)) ? $"{value.enemyPackId}-Enemy-{value.enemyId}-lv{value.lv}" : $"{value.enemyPackId}-[Pack]{data.name.value}-lv{value.lv}");
				}
				else
				{
					TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(value.enemyId);
					text = ((!(data2 != null)) ? $"{value.enemyId}-Enemy-lv{value.lv}" : $"{value.enemyId}-{data2.name.value}-lv{value.lv}");
				}
				m_enemyList.Add(new CellItemInfo
				{
					id = value.guid,
					name = text
				});
			}
		}
		m_scrollEnemy.totalCount = m_enemyList.Count;
		m_scrollEnemy.ReloadData(isReload: true);
	}

	private void RefreshWaveList()
	{
		waveDataList.Clear();
		for (int i = 0; i < m_waveList.Count; i++)
		{
			int num = i + 1;
			string f_name = ((num == m_waveList.Count) ? "+" : num.ToString());
			waveDataList.Add(new CellItemInfo
			{
				id = num,
				name = f_name,
				selected = (num == m_curSelectWave),
				f_name = f_name
			});
		}
		m_scrollWave.totalCount = waveDataList.Count;
		m_scrollWave.ReloadData(isReload: true);
	}

	private void RefreshSubWaveList()
	{
		subWaveDataList.Clear();
		List<int> list = m_waveList.get_Item(m_curSelectWave - 1);
		for (int i = 0; i < list.Count; i++)
		{
			int num = i + 1;
			string f_name = ((num == list.Count) ? "+" : num.ToString());
			subWaveDataList.Add(new CellItemInfo
			{
				id = num,
				name = f_name,
				selected = (num == m_curSelectSubWave),
				f_name = f_name
			});
		}
		m_scrollSubWave.totalCount = subWaveDataList.Count;
		m_scrollSubWave.ReloadData(isReload: true);
	}

	private void OnToggleAutoFight(bool value)
	{
		m_autoFight = value;
	}

	private void OnToggleNoTeam(bool value)
	{
		m_noTeam = value;
		BattleSimulatorManager.instance.isNoTeam = m_noTeam;
	}

	private void OnToggleRandomWave(bool value)
	{
		m_randomWave = value;
		if (value && m_fixedWave)
		{
			m_toggleFixedWave.isOn = false;
		}
	}

	private void OnToggleUseConfig(bool value)
	{
		m_useConfig = value;
		m_goUseConfig.SetActive(value);
		m_goSubWave.SetActive(value);
		m_goUseFormation.SetActive(value);
	}

	private void OnToggleFixedWave(bool value)
	{
		m_fixedWave = value;
		if (value && m_randomWave)
		{
			m_toggleRandomWave.isOn = false;
		}
	}

	private void OnToggleUseFormation(bool value)
	{
		m_useFormation = value;
	}

	private void OnToggleDpsRecord(bool value)
	{
		m_dpsRecord = value;
	}

	private void OnToggleUseEnemyPack(bool value)
	{
		m_useEnemyPack = value;
		BattleSimulatorManager.instance.battleEnemy.DeleteEnemyByWave(m_curSelectWave, m_curSelectSubWave);
		RefreshEnemyChoiceList("");
		RefreshEnemyList();
	}

	private void OnToggleIgnoreLevelPressure(bool value)
	{
		m_ignoreLevelPressure = value;
	}

	private void OnSearchValueChanged(string value)
	{
		RefreshEnemyChoiceList(value);
	}

	private void OnEnemyItemAdd(GameObject arg1, int arg2, bool arg3)
	{
		CellBaseItem componentInChildren = arg1.GetComponentInChildren<CellBaseItem>();
		if (!(componentInChildren == null))
		{
			CellItemInfo enemyItem = m_enemyList.get_Item(arg2);
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnEnemyItemClick(enemyItem);
			});
			componentInChildren.txt_name.text = enemyItem.name;
		}
	}

	private void OnChoiceEnemyItemAdd(GameObject arg1, int arg2, bool arg3)
	{
		CellBaseItem componentInChildren = arg1.GetComponentInChildren<CellBaseItem>();
		if (!(componentInChildren == null))
		{
			CellItemInfo enemyItem = m_enemyChoiceList.get_Item(arg2);
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnChoiceEnemyItemClick(enemyItem);
			});
			componentInChildren.txt_name.text = enemyItem.name;
		}
	}

	private void OnPlanItemAdd(GameObject arg1, int arg2, bool arg3)
	{
		CellBaseItem componentInChildren = arg1.GetComponentInChildren<CellBaseItem>();
		if (!(componentInChildren == null))
		{
			CellItemInfo planItem = m_planlist.get_Item(arg2);
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnPlanItemClick(planItem);
			});
			componentInChildren.txt_name.text = planItem.name;
		}
	}

	private void OnWaveItemAdd(GameObject arg1, int arg2, bool arg3)
	{
		CellWaveItem componentInChildren = arg1.GetComponentInChildren<CellWaveItem>();
		if (!(componentInChildren == null))
		{
			CellItemInfo waveData = waveDataList.get_Item(arg2);
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnWaveItemClick(waveData);
			});
			componentInChildren.txt_name.text = waveData.name;
			componentInChildren.txt_f_name.text = waveData.f_name;
			componentInChildren.go_front_img.SetActive(waveData.selected);
		}
	}

	private void OnSubWaveItemAdd(GameObject arg1, int arg2, bool arg3)
	{
		CellWaveItem componentInChildren = arg1.GetComponentInChildren<CellWaveItem>();
		if (!(componentInChildren == null))
		{
			CellItemInfo subWaveData = subWaveDataList.get_Item(arg2);
			componentInChildren.onClick.onClick.RemoveAllListeners();
			componentInChildren.onClick.onClick.AddListener(() =>
			{
				OnSubWaveItemClick(subWaveData);
			});
			componentInChildren.txt_name.text = subWaveData.name;
			componentInChildren.txt_f_name.text = subWaveData.f_name;
			componentInChildren.go_front_img.SetActive(subWaveData.selected);
		}
	}

	private void OnEnemyItemClick(CellItemInfo data)
	{
		BattleSimulatorManager.instance.battleEnemy.DeleteEnemyItem(data.id, m_curSelectWave, m_curSelectSubWave);
		RefreshEnemyList();
	}

	private void OnPlanItemClick(CellItemInfo data)
	{
		if (m_type == PageType.Load)
		{
			BattleSimulatorManager.instance.battleEnemy.ResetLoadEnemy(data.id);
		}
		else if (m_type == PageType.Save)
		{
			BattleSimulatorManager.instance.battleEnemy.SaveCurEnemy(data.id);
		}
		RefreshType(PageType.Enemy);
	}

	private void OnChoiceEnemyItemClick(CellItemInfo data)
	{
		if (int.TryParse(m_inputChoiceLv.text, out var result))
		{
			if (m_useEnemyPack)
			{
				TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(data.id);
				if (data2 != null)
				{
					BattleSimulatorManager.instance.battleEnemy.CreateEnemyItem(data2.enemyId, result, m_curSelectWave, m_curSelectSubWave, data2.id);
				}
			}
			else
			{
				BattleSimulatorManager.instance.battleEnemy.CreateEnemyItem(data.id, result, m_curSelectWave, m_curSelectSubWave, 0);
			}
		}
		RefreshEnemyList();
	}

	private void OnWaveItemClick(CellItemInfo data)
	{
		int id = data.id;
		if (id == m_waveList.Count)
		{
			m_waveList.Add(new List<int> { 1, 2 });
			m_curSelectWave = id;
			m_curSelectSubWave = 1;
			RefreshWaveList();
		}
		else
		{
			m_curSelectWave = id;
			m_curSelectSubWave = 1;
		}
		RefreshSubWaveList();
		RefreshEnemyList();
	}

	private void OnSubWaveItemClick(CellItemInfo data)
	{
		int id = data.id;
		List<int> list = m_waveList.get_Item(m_curSelectWave - 1);
		if (id == list.Count)
		{
			int item = list.Count + 1;
			list.Add(item);
			m_curSelectSubWave = id;
			RefreshSubWaveList();
		}
		else
		{
			m_curSelectSubWave = id;
		}
		RefreshEnemyList();
	}

	public void OnClickNowBattle()
	{
		BattleSimulatorManager.SetBattleSimulationInfo(m_useConfig, m_randomWave, m_fixedWave, m_useFormation, m_dpsRecord, m_autoFight, (!string.IsNullOrEmpty(m_inputWaveCount.text)) ? int.Parse(m_inputWaveCount.text) : 0, (!m_useConfig) ? 1 : int.Parse(m_inputDifficultId.text), (!m_useConfig) ? 1 : int.Parse(m_inputSubWave.text), m_ignoreLevelPressure);
		BattleSimulatorManager.SetBattleSimulationMonsterList(GetDebugEnemyList());
		UIManager.Close(name);
		BattleFieldUtility.StartDebugBattle();
	}

	public void OnClickAdd()
	{
		if (string.IsNullOrEmpty(m_inputEnemyId.text) || string.IsNullOrEmpty(m_inputLv.text) || !int.TryParse(m_inputEnemyId.text, out var result) || !int.TryParse(m_inputLv.text, out var result2))
		{
			return;
		}
		if (m_useEnemyPack)
		{
			TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(result);
			if (data == null)
			{
				Debug.LogError("无效的敌人ID");
				return;
			}
			BattleSimulatorManager.instance.battleEnemy.CreateEnemyItem(data.enemyId, result2, m_curSelectWave, m_curSelectSubWave, data.id);
		}
		else
		{
			if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(result) == null)
			{
				Debug.LogError("无效的敌人ID");
				return;
			}
			BattleSimulatorManager.instance.battleEnemy.CreateEnemyItem(result, result2, m_curSelectWave, m_curSelectSubWave, 0);
		}
		RefreshEnemyList();
	}

	public void OnClickSaveConfig()
	{
		RefreshType(PageType.Save);
	}

	public void OnClickLoadConfig()
	{
		RefreshType(PageType.Load);
	}

	public void OnClickDelWave()
	{
		if (m_waveList.Count > 2)
		{
			m_waveList.RemoveAt(m_curSelectWave - 1);
			BattleSimulatorManager.instance.battleEnemy.DeleteEnemyByWave(m_curSelectWave);
			m_curSelectWave = ((m_curSelectWave == m_waveList.Count) ? 1 : m_curSelectWave);
			m_curSelectSubWave = 1;
			RefreshWaveList();
			RefreshSubWaveList();
			RefreshEnemyList();
		}
	}

	public void OnClickDelSubWave()
	{
		List<int> list = m_waveList.get_Item(m_curSelectWave - 1);
		if (list.Count > 2)
		{
			list.RemoveAt(m_curSelectSubWave - 1);
			BattleSimulatorManager.instance.battleEnemy.DeleteEnemyByWave(m_curSelectWave, m_curSelectSubWave);
			m_curSelectSubWave = ((m_curSelectSubWave == list.Count) ? 1 : m_curSelectSubWave);
			RefreshSubWaveList();
			RefreshEnemyList();
		}
	}

	private List<EntityManager.CreateMonsterData> GetDebugEnemyList()
	{
		Dictionary<int, BattleEnemyItem> enemyDic = BattleSimulatorManager.instance.battleEnemy.GetEnemyDic();
		List<BattleEnemyItem> list = new List<BattleEnemyItem>();
		foreach (KeyValuePair<int, BattleEnemyItem> item2 in enemyDic)
		{
			list.Add(item2.Value);
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		Vector3 vector = Vector3.zero;
		Vector3 euler = Vector3.zero;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			vector = controllingEntity.entity.data.GetPosition();
			euler = controllingEntity.entity.data.GetRotation().eulerAngles;
		}
		BattleSetPosInfo[] array = new BattleSetPosInfo[20];
		for (int i = 0; i < 20; i++)
		{
			array[i] = BattleSimulatorManager.instance.battleEnemy.CreateEnemySetInfo(i + 1, vector + new Vector3(0f, 0f, 2 * (i + 1)), Quaternion.Euler(euler));
		}
		List<EntityManager.CreateMonsterData> list2 = new List<EntityManager.CreateMonsterData>();
		for (int j = 0; j < list.Count; j++)
		{
			BattleEnemyItem battleEnemyItem = list.get_Item(j);
			EntityManager.CreateMonsterData item = new EntityManager.CreateMonsterData
			{
				guid = battleEnemyItem.guid,
				enemyPackId = battleEnemyItem.enemyPackId,
				configID = battleEnemyItem.enemyId,
				lv = battleEnemyItem.lv,
				waveId = battleEnemyItem.waveId,
				subWaveId = battleEnemyItem.subWaveId,
				position = array[j].pos,
				rotation = array[j].rot,
				campType = ECampType.Monster
			};
			list2.Add(item);
		}
		return list2;
	}
}
