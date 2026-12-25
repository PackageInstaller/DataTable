using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProCollectionUICtrl : UIControllerBase
{
	public int m_entryId;

	public ConfigDataJiuRuProEntryInfo m_entryInfo;

	public JiuRuProCollectionPanelType m_panelType;

	private bool m_isAffixInit;

	private bool m_isBossInit;

	private bool m_isTrapInit;

	private bool m_isMapInit;

	private JiuRuProAffixCollectionPageUICtrl m_affixPanelCtrl;

	private JiuRuProBossCollectionPageUICtrl m_bossPanelCtrl;

	private JiuRuProTrapCollectionPageUICtrl m_trapPanelCtrl;

	private JiuRuProMapCollectionPageUICtrl m_mapPanelCtrl;

	private JiuRuTowerAffixInfoDescUIController m_descCtrl;

	[AutoBind("./Detail/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descPanel;

	[AutoBind("./Detail/StepPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixPanel;

	[AutoBind("./Detail/BossPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossPanel;

	[AutoBind("./Detail/TrapPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_trapPanel;

	[AutoBind("./Detail/MapPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mapPanel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./ToggleState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelTypeCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_quitBtn;

	[AutoBind("./Detail/BGImages/ToggleGroup/StepToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_affixToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/BossToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bossToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/TrapToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_trapToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/MapToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mapToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/StepToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_affixToggleState;

	[AutoBind("./Detail/BGImages/ToggleGroup/BossToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bossToggleState;

	[AutoBind("./Detail/BGImages/ToggleGroup/TrapToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_trapToggleState;

	[AutoBind("./Detail/BGImages/ToggleGroup/MapToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mapToggleState;

	public event Action EventOnQuitBtnClick;

	public event Action<JiuRuProCollectionPanelType> EventOnPanelTypeChange;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_descCtrl = m_descPanel.AddPrefabController<JiuRuTowerAffixInfoDescUIController>();
		m_affixPanelCtrl = m_affixPanel.AddPrefabController<JiuRuProAffixCollectionPageUICtrl>();
		m_bossPanelCtrl = m_bossPanel.AddPrefabController<JiuRuProBossCollectionPageUICtrl>();
		m_trapPanelCtrl = m_trapPanel.AddPrefabController<JiuRuProTrapCollectionPageUICtrl>();
		m_mapPanelCtrl = m_mapPanel.AddPrefabController<JiuRuProMapCollectionPageUICtrl>();
		m_affixPanelCtrl.EventOnAffixDescBtnClick += OnAffixItemBtnClick;
		m_bossPanelCtrl.EventOnBossDescBtnClick += OnAffixItemBtnClick;
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_affixToggle.onClick.AddListener(() =>
		{
			OnPanelTypeChange(JiuRuProCollectionPanelType.Affix);
		});
		m_bossToggle.onClick.AddListener(() =>
		{
			OnPanelTypeChange(JiuRuProCollectionPanelType.Boss);
		});
		m_trapToggle.onClick.AddListener(() =>
		{
			OnPanelTypeChange(JiuRuProCollectionPanelType.Trap);
		});
		m_mapToggle.onClick.AddListener(() =>
		{
			OnPanelTypeChange(JiuRuProCollectionPanelType.Map);
		});
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(JiuRuProCollectionPanelType p1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (jiuRuProEntryInfo != null)
		{
			m_entryId = jiuRuProEntryInfo.EntryId;
			m_entryInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(m_entryId);
			SetPanelType(p1);
			UpdatePanelByType(p1);
		}
	}

	private void SetPanelType(JiuRuProCollectionPanelType p1)
	{
		m_panelType = p1;
		m_panelTypeCtrl.SetToUIStateExtra(GetUIStateByPanelType(p1));
		m_affixToggleState.SetToUIStateExtra((p1 == JiuRuProCollectionPanelType.Affix) ? "Select" : "Unselect");
		m_bossToggleState.SetToUIStateExtra((p1 == JiuRuProCollectionPanelType.Boss) ? "Select" : "Unselect");
		m_trapToggleState.SetToUIStateExtra((p1 == JiuRuProCollectionPanelType.Trap) ? "Select" : "Unselect");
		m_mapToggleState.SetToUIStateExtra((p1 == JiuRuProCollectionPanelType.Map) ? "Select" : "Unselect");
	}

	private string GetUIStateByPanelType(JiuRuProCollectionPanelType p1)
	{
		switch (p1)
		{
		case JiuRuProCollectionPanelType.Affix:
			return "Step";
		case JiuRuProCollectionPanelType.Boss:
			return "Boss";
		case JiuRuProCollectionPanelType.Trap:
			return "Trap";
		case JiuRuProCollectionPanelType.Map:
			return "Map";
		default:
			Debug.LogError("JiuRuProCollectionUICtrl GetStateByPanelType error! type:" + p1);
			return null;
		}
	}

	private void UpdatePanelByType(JiuRuProCollectionPanelType p1)
	{
		switch (p1)
		{
		case JiuRuProCollectionPanelType.Affix:
			UpdateAffixPanel();
			break;
		case JiuRuProCollectionPanelType.Boss:
			UpdateBossPanel();
			break;
		case JiuRuProCollectionPanelType.Trap:
			UpdateTrapPanel();
			break;
		case JiuRuProCollectionPanelType.Map:
			UpdateMapPanel();
			break;
		default:
			Debug.LogError("JiuRuProCollectionUICtrl UpdatePanelByType error! type:" + p1);
			break;
		}
	}

	private void UpdateAffixPanel()
	{
		if (m_isAffixInit)
		{
			return;
		}
		m_isAffixInit = true;
		Dictionary<int, ConfigDataJiuRuProLevelInfo> allConfigDataJiuRuProLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataJiuRuProLevelInfo();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataJiuRuProLevelInfo> item in allConfigDataJiuRuProLevelInfo)
		{
			if (item.Value.GroupId == m_entryInfo.NormalGroupId)
			{
				hashSet.Add(item.Value.LevelRuleId);
			}
			else if (item.Value.GroupId == m_entryInfo.InfinityGroupId)
			{
				hashSet2.Add(item.Value.LevelRuleId);
			}
		}
		m_affixPanelCtrl.UpdateView(hashSet.ToList(), hashSet2.ToList());
	}

	private void UpdateBossPanel()
	{
		if (m_isBossInit)
		{
			return;
		}
		m_isBossInit = true;
		List<int> jiuRuProBattleSceneIds = ConfigDataLoader.Instance.GetJiuRuProBattleSceneIds(m_entryInfo.BattleSceneGroupId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in jiuRuProBattleSceneIds)
		{
			ConfigDataJiuRuProBattleSceneInfo configDataJiuRuProBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProBattleSceneInfo(item);
			if (configDataJiuRuProBattleSceneInfo == null || configDataJiuRuProBattleSceneInfo.RandomSummonHeroGroup == null)
			{
				continue;
			}
			foreach (int item2 in configDataJiuRuProBattleSceneInfo.RandomSummonHeroGroup)
			{
				hashSet.Add(item2);
			}
		}
		List<int> list3 = hashSet.ToList();
		list3.Sort();
		foreach (int item3 in list3)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item3);
			if (configDataJiuRuProCharacterGroupInfo != null && configDataJiuRuProCharacterGroupInfo.HeroCharacterList != null)
			{
				if (configDataJiuRuProCharacterGroupInfo.HeroCharacterList.Count == 2)
				{
					list.AddRange(configDataJiuRuProCharacterGroupInfo.HeroCharacterList);
					list2.Add(configDataJiuRuProCharacterGroupInfo.AffixId);
				}
				else
				{
					Debug.LogError("JiuRuProCharacterGroupInfo.HeroCharacterList Error! CharacterGroupId:" + configDataJiuRuProCharacterGroupInfo.ID);
				}
			}
		}
		StartCoroutine(m_bossPanelCtrl.UpdateView(list, list2));
	}

	private void UpdateTrapPanel()
	{
		if (m_isTrapInit)
		{
			return;
		}
		m_isTrapInit = true;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataJiuRuProBattleSceneInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJiuRuProBattleSceneInfo())
		{
			if (item.Value.GroupId == m_entryInfo.BattleSceneGroupId)
			{
				list.Add(item.Key);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in list)
		{
			foreach (int item3 in ConfigDataLoader.Instance.GetConfigDataJiuRuProBattleSceneInfo(item2).RandomSummonFacilitieGroup)
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item3);
				if (configDataJiuRuProCharacterGroupInfo == null && configDataJiuRuProCharacterGroupInfo.FacilitieList != null && configDataJiuRuProCharacterGroupInfo.FacilitieCount != 0)
				{
					continue;
				}
				foreach (int facilitie in configDataJiuRuProCharacterGroupInfo.FacilitieList)
				{
					hashSet.Add(facilitie);
				}
			}
			foreach (BattleSceneFaciliteActorSetupInfo faciliteActorSetup in ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(item2).FaciliteActorSetups)
			{
				hashSet.Add(faciliteActorSetup.FaciliteId);
			}
		}
		m_trapPanelCtrl.UpdateView(hashSet.ToList());
	}

	private void UpdateMapPanel()
	{
		if (!m_isMapInit)
		{
			m_isMapInit = true;
			List<int> jiuRuProBattleSceneIds = ConfigDataLoader.Instance.GetJiuRuProBattleSceneIds(m_entryInfo.BattleSceneGroupId);
			m_mapPanelCtrl.UpdateMapItem(jiuRuProBattleSceneIds);
		}
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnPanelTypeChange(JiuRuProCollectionPanelType p1)
	{
		if (EventOnPanelTypeChange != null)
		{
			EventOnPanelTypeChange(p1);
		}
	}

	public void SetEventOnBossBtnClick(Action<int> p1)
	{
		m_bossPanelCtrl.EventOnBossBtnClick += p1;
	}

	private void OnAffixItemBtnClick(int p1)
	{
		m_descCtrl.UpdateJiuRuProPanel(p1);
	}
}
