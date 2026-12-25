using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LevelUIController : UIControllerBase
{
	private List<LeveItemUIController> m_levelItemLst = new List<LeveItemUIController>();

	private List<ConfigDataBattleLevelInfo> m_levelInfoLst = new List<ConfigDataBattleLevelInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./LevelTypeUI/BackMapBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_backButton;

	[AutoBind("./LevelTypeUI", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_levelType;

	[AutoBind("./LevelTypeUI/LevelTypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_levelTypeGroup;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_0", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem0;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_1", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem1;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_2", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem2;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_3", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem3;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_4", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem4;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_5", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem5;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_6", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem6;

	[AutoBind("./LevelTypeUI/LevelTypeGroup/Viewport/Content/LevelItem_7", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_levelItem7;

	[AutoBind("./LevelSelectUI/BackBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_selectBackButton;

	[AutoBind("./LevelSelectUI", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_selectLevel;

	[AutoBind("./LevelSelectUI/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_levelBox;

	[AutoBind("./LevelSelectUI/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleGroup m_toggleGroup;

	[AutoBind("./LevelSelectUI/Scroll View/LevelItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_levelItem;

	public event Action<int> EventSelectScene;

	private void EventOnLevelSelected(int p1)
	{
		if (EventSelectScene != null)
		{
			EventSelectScene(p1);
		}
	}

	public void InitializeSceneList()
	{
		Dictionary<int, ConfigDataBattleSceneInfo> allConfigDataBattleSceneInfo = ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo();
		bool flag = true;
		LeveItemUIController leveItemUIController = null;
		foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item in allConfigDataBattleSceneInfo)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_levelItem);
			gameObject.transform.SetParent(m_levelBox, worldPositionStays: false);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			LeveItemUIController component = gameObject.GetComponent<LeveItemUIController>();
			component.Initialize(item.Value);
			component.EventOnToggleClick += EventOnLevelSelected;
			if (flag)
			{
				leveItemUIController = component;
				flag = false;
			}
		}
		_ = leveItemUIController != null;
	}

	public void ShowTypeUI()
	{
		m_levelType.gameObject.SetActiveSafely(p2: true);
		m_selectLevel.gameObject.SetActiveSafely(p2: false);
		Dictionary<int, ConfigDataBattleLevelGroupInfo> allConfigDataBattleLevelGroupInfo = ConfigDataLoader.Instance.GetAllConfigDataBattleLevelGroupInfo();
		List<Button> list = new List<Button> { m_levelItem0, m_levelItem1, m_levelItem2, m_levelItem3, m_levelItem4, m_levelItem5, m_levelItem6, m_levelItem7 };
		foreach (KeyValuePair<int, ConfigDataBattleLevelGroupInfo> item in allConfigDataBattleLevelGroupInfo)
		{
			if (list.Count > 0)
			{
				RfcTypeItem(list.get_Item(0).transform, item.Value);
				list.RemoveAt(0);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (Button item2 in list)
		{
			item2.gameObject.SetActiveSafely(p2: false);
		}
	}

	public void ShowSelectByLevelId(int p1)
	{
		ConfigDataBattleLevelInfo configDataBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataBattleLevelInfo(p1);
		ShowSelectList(configDataBattleLevelInfo.Group);
	}

	public void ShowSelectList(GroupType p1)
	{
		m_levelType.gameObject.SetActiveSafely(p2: false);
		m_selectLevel.gameObject.SetActiveSafely(p2: true);
		InitShowLevellst(p1);
		bool flag = true;
		LeveItemUIController leveItemUIController = null;
		for (int i = 0; i < m_levelInfoLst.Count; i++)
		{
			LeveItemUIController leveItemUIController2;
			if (i < m_levelItemLst.Count)
			{
				leveItemUIController2 = m_levelItemLst.get_Item(i);
			}
			else
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_levelItem);
				gameObject.transform.SetParent(m_levelBox, worldPositionStays: false);
				PrefabControllerCreater.CreateAllControllers(gameObject);
				leveItemUIController2 = gameObject.GetComponent<LeveItemUIController>();
				m_levelItemLst.Add(leveItemUIController2);
			}
			if (flag)
			{
				leveItemUIController = leveItemUIController2;
				flag = false;
			}
			if ((bool)leveItemUIController2)
			{
				leveItemUIController2.Initialize(m_levelInfoLst.get_Item(i));
				leveItemUIController2.gameObject.SetActiveSafely(p2: true);
				_ = leveItemUIController != null;
			}
		}
		if (m_levelInfoLst.Count < m_levelItemLst.Count)
		{
			for (int j = m_levelInfoLst.Count; j < m_levelItemLst.Count; j++)
			{
				m_levelItemLst.get_Item(j).gameObject.SetActiveSafely(p2: false);
			}
		}
		m_levelItem.gameObject.SetActiveSafely(p2: false);
	}

	private void InitShowLevellst(GroupType p1)
	{
		m_levelInfoLst.Clear();
		foreach (KeyValuePair<int, ConfigDataBattleLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleLevelInfo())
		{
			if (item.Value.Group == p1)
			{
				m_levelInfoLst.Add(item.Value);
			}
		}
	}

	private void RfcTypeItem(Transform p1, ConfigDataBattleLevelGroupInfo p2)
	{
		if (p1 == null)
		{
			Debug.LogError("in levelUiController, RfcTypeItem Error ");
			return;
		}
		p1.gameObject.SetActiveSafely(p2: true);
		Text component = p1.Find("LevelTypeName").GetComponent<Text>();
		if ((bool)component)
		{
			component.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		}
	}

	public UIProcess CreatePrepareUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Start" : "LevelSelect", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
