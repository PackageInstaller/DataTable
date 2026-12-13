using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class GamePlotEntranceUIController : UIControllerBase
{
	private List<CommonUIStateController> m_tabBtnStates = new List<CommonUIStateController>();

	private List<Type> m_subEntranceTypes = new List<Type>
	{
		typeof(GamePlotSubEntrance1UIController),
		typeof(GamePlotSubEntrance2UIController),
		typeof(GamePlotSubEntrance3UIController),
		typeof(GamePlotSubEntrance4UIController)
	};

	private Dictionary<int, List<GamePlotSubEntranceUIControllerBase>> m_subEntranceCtrls = new Dictionary<int, List<GamePlotSubEntranceUIControllerBase>>();

	private List<Transform> m_subEntranceRoots = new List<Transform>();

	private readonly Dictionary<int, string> TabStateNameDict = new Dictionary<int, string>
	{
		{ 0, "Blue" },
		{ 1, "Yellow" },
		{ 2, "Yellow" },
		{ 3, "Yellow" }
	};

	private readonly List<string> BgStates = new List<string> { "BG01", "BG02", "BG03", "BG04" };

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BGSwitch", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgState;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleState;

	[AutoBind("./StoryGroupRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_subEntryState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainButton;

	[AutoBind("./StoryGroupRoot", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_storyGroupRoot;

	[AutoBind("./LevelListToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_levelListToggleGroup;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelTitle;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	public Action ActionOnCloseBtnClick { get; set; }

	public Action ActionOnQuickMenuBtnClick { get; set; }

	public Action<int> ActionOnSubEntryClick { get; set; }

	public Action<int> ActionOnEntryTabClick { get; set; }

	public int CurrentEntryTabIdx { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_explainButton.AddClickListener(OnExplainButtonClick);
		m_mainButton.AddClickListener(OnQuickMenuBtnClick);
		m_subEntranceRoots.Clear();
		for (int num = 0; num < m_storyGroupRoot.childCount; num++)
		{
			Transform child = m_storyGroupRoot.GetChild(num);
			if (!child.name.StartsWith("StoryGroup"))
			{
				continue;
			}
			m_subEntranceRoots.Add(child);
			if (num >= m_subEntranceTypes.Count)
			{
				continue;
			}
			m_subEntranceCtrls.set_Item(num, new List<GamePlotSubEntranceUIControllerBase>());
			Type type = m_subEntranceTypes.get_Item(num);
			for (int num2 = 0; num2 < child.childCount; num2++)
			{
				Transform child2 = child.GetChild(num2);
				if (child2.name.StartsWith("StoryItem"))
				{
					GamePlotSubEntranceUIControllerBase gamePlotSubEntranceUIControllerBase = PrefabControllerBase.AddControllerToGameObject(child2.gameObject, "./", new TypeDNName(type.FullName), type.Name, null, _1: true) as GamePlotSubEntranceUIControllerBase;
					if (gamePlotSubEntranceUIControllerBase != null)
					{
						gamePlotSubEntranceUIControllerBase.ActionOnSubEntryClick = OnSubEntryClicked;
						m_subEntranceCtrls.get_Item(num).Add(gamePlotSubEntranceUIControllerBase);
					}
				}
			}
		}
		for (int num3 = 0; num3 < m_levelListToggleGroup.childCount; num3++)
		{
			Transform child3 = m_levelListToggleGroup.GetChild(num3);
			if (child3.name.StartsWith("Toggle"))
			{
				ButtonEx component = child3.GetComponent<ButtonEx>();
				CommonUIStateController component2 = child3.GetComponent<CommonUIStateController>();
				m_tabBtnStates.Add(component2);
				int idx = num3;
				component.AddClickListener(() =>
				{
					OnEntryTabClicked(idx);
				});
			}
		}
	}

	public void ShowUI(int _1 = 0)
	{
		CurrentEntryTabIdx = _1;
		FillTabEntryInfo(_1);
		UpdateTabState(_1);
	}

	public UIProcess CreateProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateProgress()
	{
		m_subEntranceCtrls.get_Item(CurrentEntryTabIdx).ForEach((GamePlotSubEntranceUIControllerBase gamePlotSubEntranceUIControllerBase) =>
		{
			gamePlotSubEntranceUIControllerBase.UpdateProgress();
		});
	}

	private void FillTabEntryInfo(int _1)
	{
		for (int i = 0; i < m_subEntranceRoots.Count; i++)
		{
			m_subEntranceRoots.get_Item(i).gameObject.SetActive(i == _1);
		}
		int tabCatalogInfoIdByTabIdx = GamePlotUtil.GetTabCatalogInfoIdByTabIdx(_1);
		ConfigDataStorySumEntryInfo configDataStorySumEntryInfo = ConfigDataLoader.Instance.GetConfigDataStorySumEntryInfo(tabCatalogInfoIdByTabIdx);
		if (configDataStorySumEntryInfo == null || !m_subEntranceCtrls.ContainsKey(_1))
		{
			return;
		}
		for (int j = 0; j < m_subEntranceCtrls.get_Item(_1).Count; j++)
		{
			if (j >= configDataStorySumEntryInfo.DirIds.Count)
			{
				m_subEntranceCtrls.get_Item(_1).get_Item(j).SetActive(_1: false);
				continue;
			}
			int num = configDataStorySumEntryInfo.DirIds.get_Item(j);
			m_subEntranceCtrls.get_Item(_1).get_Item(j).FillEntryInfo(num);
			RedPointComponent redPoint = m_subEntranceCtrls.get_Item(_1).get_Item(j).m_redPoint;
			if (redPoint != null)
			{
				redPoint._0024Dpb(0, tabCatalogInfoIdByTabIdx, _1: false);
				redPoint._0024Dpb(1, num, _1: false);
				redPoint._0024cpb();
			}
		}
		m_subEntryState.SetToUIStateExtra("Show");
	}

	private void OnSubEntryClicked(int _1)
	{
		ActionOnSubEntryClick?.Invoke(_1);
	}

	private void OnEntryTabClicked(int _1)
	{
		CurrentEntryTabIdx = _1;
		UpdateTabState(_1);
		FillTabEntryInfo(_1);
		ActionOnEntryTabClick?.Invoke(_1);
	}

	private void UpdateTabState(int _1)
	{
		_ = string.Empty;
		TabStateNameDict.TryGetValue(_1, out var value);
		string text = "Select_" + value;
		string text2 = "UnSelect_" + value;
		for (int i = 0; i < m_tabBtnStates.Count; i++)
		{
			m_tabBtnStates.get_Item(i).SetToUIStateExtra((i == _1) ? text : text2);
			RedPointComponent component = m_levelListToggleGroup.GetChild(i).GetComponent<RedPointComponent>();
			if (component != null)
			{
				int tabCatalogInfoIdByTabIdx = GamePlotUtil.GetTabCatalogInfoIdByTabIdx(i);
				component._0024Dpb(0, tabCatalogInfoIdByTabIdx);
				component._0024cpb();
			}
		}
		if (_1 < BgStates.Count)
		{
			m_bgState.SetToUIStateExtra(BgStates.get_Item(_1));
		}
		m_titleState.SetToUIStateExtra((_1 + 1).ToString());
	}

	private void OnExplainButtonClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_StorySummaryEntrance);
	}

	private void OnQuickMenuBtnClick()
	{
		ActionOnQuickMenuBtnClick?.Invoke();
	}
}
