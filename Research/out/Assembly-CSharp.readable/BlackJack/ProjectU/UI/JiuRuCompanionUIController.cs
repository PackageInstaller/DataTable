using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionUIController : UIControllerBase
{
	private GameObjectPool<JiuRuCompanionRewardItemUIController> m_rewardPool = new GameObjectPool<JiuRuCompanionRewardItemUIController>();

	private List<JiuRuCompanionLevelTabItemUIController> m_leveTabList = new List<JiuRuCompanionLevelTabItemUIController>();

	private List<JiuRuCompanionLevelItemUIController> m_levelItemList = new List<JiuRuCompanionLevelItemUIController>();

	private List<JiuRuCompanionRewardItemUIController> m_rewardItemList = new List<JiuRuCompanionRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detaill/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detaill/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detaill/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Detaill/Margin/RightRoot/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelTabRoot;

	[AutoBind("./Detaill/Margin/RewardList/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardRoot;

	[AutoBind("./Detaill/Margin/RewardList/ScrollView/Viewport/Content/RewardGroupItem", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardItemObj;

	[AutoBind("./Prefab/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardIconObj;

	[AutoBind("./Detaill/MidRoot/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./Detaill/EquipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./Detaill/EquipButton/ChuanGongTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSeparatorChuanGongObj;

	[AutoBind("./Detaill/EventTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public event Action<int> EventOnLevelTabItemClick;

	public event Action<int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuCompanionRewardIconUIController>(m_rewardIconObj);
		GameObjectUtility.AddControllerToGameObject<JiuRuCompanionRewardItemUIController>(m_rewardItemObj.gameObject).CreateItem(m_rewardIconObj);
		m_rewardPool.Setup(m_rewardItemObj.gameObject, m_rewardRoot.gameObject);
		m_rewardItemObj.SetActiveSafely(p2: false);
		m_levelItemList.Clear();
		m_leveTabList.Clear();
		foreach (GameObject child in m_levelItemRoot.GetChildren())
		{
			JiuRuCompanionLevelItemUIController item = GameObjectUtility.AddControllerToGameObject<JiuRuCompanionLevelItemUIController>(child);
			m_levelItemList.Add(item);
		}
		foreach (GameObject child2 in m_levelTabRoot.GetChildren())
		{
			JiuRuCompanionLevelTabItemUIController item2 = GameObjectUtility.AddControllerToGameObject<JiuRuCompanionLevelTabItemUIController>(child2);
			m_leveTabList.Add(item2);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetLevelCompUIProcess()
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024rYd();
		foreach (JiuRuCompanionLevelItemUIController levelItem in m_levelItemList)
		{
			if (!dictionary.ContainsKey(levelItem.Type))
			{
				list.Add(new UIPlayingEffectInfo(levelItem.m_selectStateCtrl, "LevelUp", p3: false, p4: true));
			}
		}
		if (list.Count > 0)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list.ToArray());
		}
		return null;
	}

	public void InitPanel(int p1, List<int> p2, List<JiuruCompanionEnterType> p3, List<int> p4, int p5)
	{
		m_rewardPool.Deactive();
		m_rewardItemList.Clear();
		foreach (int item in p2)
		{
			ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(item);
			bool p6 = false;
			JiuRuCompanionRewardItemUIController jiuRuCompanionRewardItemUIController = m_rewardPool.Allocate(out p6);
			if (p6)
			{
				jiuRuCompanionRewardItemUIController.Init(configDataJiuruCompanionGradeInfo.ID);
			}
			m_rewardItemList.Add(jiuRuCompanionRewardItemUIController);
		}
		float y = m_rewardRoot.GetComponent<GridLayoutGroup>().cellSize.y;
		int num = p2.IndexOf(p1);
		float y2 = Mathf.Min((float)p2.Count * y - m_rewardRoot.rect.height, (float)num * y);
		Vector2 anchoredPosition = m_rewardRoot.anchoredPosition;
		anchoredPosition.y = y2;
		m_rewardRoot.anchoredPosition = anchoredPosition;
		for (int i = 0; i < m_levelItemList.Count; i++)
		{
			if (i < p3.Count)
			{
				m_levelItemList.get_Item(i).SetActiveSafely(p2: true);
				m_levelItemList.get_Item(i).InitItem(p3.get_Item(i));
				m_levelItemList.get_Item(i).EventOnButtonClick += OnLevelItemClick;
			}
			else
			{
				m_levelItemList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		for (int j = 0; j < m_leveTabList.Count; j++)
		{
			if (j < p4.Count)
			{
				m_leveTabList.get_Item(j).SetActiveSafely(p2: true);
				m_leveTabList.get_Item(j).Init(p4.get_Item(j));
				m_leveTabList.get_Item(j).EventOnButtonClick += OnLevelTabItemClick;
			}
			else
			{
				m_leveTabList.get_Item(j).SetActiveSafely(p2: false);
			}
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p5);
		if (iLBOperationalActivityBase != null)
		{
			string arg = iLBOperationalActivityBase._0024Gke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			string arg2 = iLBOperationalActivityBase._0024hke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			m_timeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded));
		}
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_JiuruCompanion, p5);
		m_equipSeparatorChuanGongObj.SetActiveSafely(equipSeparatorTypeInfoByActivity != null && equipSeparatorTypeInfoByActivity.CharKongFu > 0);
	}

	public void UpdatePanel(int p1, int p2)
	{
		foreach (JiuRuCompanionLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.UpdateItem(p1, p2);
		}
		foreach (JiuRuCompanionLevelTabItemUIController leveTab in m_leveTabList)
		{
			leveTab.RefreshItem(p1);
		}
		foreach (JiuRuCompanionRewardItemUIController rewardItem in m_rewardItemList)
		{
			rewardItem.UpdateItem(p1, p2);
		}
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024rYd();
		m_resetButton.SetActiveSafely(dictionary.Count > 0);
	}

	private void OnLevelTabItemClick(int p1)
	{
		if (EventOnLevelTabItemClick != null)
		{
			EventOnLevelTabItemClick(p1);
		}
	}

	private void OnLevelItemClick(int p1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1);
		}
	}
}
