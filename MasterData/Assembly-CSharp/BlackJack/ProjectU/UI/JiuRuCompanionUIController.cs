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
		m_rewardItemObj.SetActiveSafely(_1: false);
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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetLevelCompUIProcess()
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024Ktd();
		foreach (JiuRuCompanionLevelItemUIController levelItem in m_levelItemList)
		{
			if (!dictionary.ContainsKey(levelItem.Type))
			{
				list.Add(new UIPlayingEffectInfo(levelItem.m_selectStateCtrl, "LevelUp", false, true));
			}
		}
		if (list.Count > 0)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, list.ToArray());
		}
		return null;
	}

	public void InitPanel(int _1, List<int> _1, List<JiuruCompanionEnterType> _1, List<int> _1, int _1)
	{
		m_rewardPool.Deactive();
		m_rewardItemList.Clear();
		foreach (int item in _1)
		{
			ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(item);
			bool _2 = false;
			JiuRuCompanionRewardItemUIController jiuRuCompanionRewardItemUIController = m_rewardPool.Allocate(out _2);
			if (_2)
			{
				jiuRuCompanionRewardItemUIController.Init(configDataJiuruCompanionGradeInfo.ID);
			}
			m_rewardItemList.Add(jiuRuCompanionRewardItemUIController);
		}
		float y = m_rewardRoot.GetComponent<GridLayoutGroup>().cellSize.y;
		int num = _1.IndexOf(_1);
		float y2 = Mathf.Min((float)_1.Count * y - m_rewardRoot.rect.height, (float)num * y);
		Vector2 anchoredPosition = m_rewardRoot.anchoredPosition;
		anchoredPosition.y = y2;
		m_rewardRoot.anchoredPosition = anchoredPosition;
		for (int i = 0; i < m_levelItemList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_levelItemList.get_Item(i).SetActiveSafely(_1: true);
				m_levelItemList.get_Item(i).InitItem(_1.get_Item(i));
				m_levelItemList.get_Item(i).EventOnButtonClick += OnLevelItemClick;
			}
			else
			{
				m_levelItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		for (int j = 0; j < m_leveTabList.Count; j++)
		{
			if (j < _1.Count)
			{
				m_leveTabList.get_Item(j).SetActiveSafely(_1: true);
				m_leveTabList.get_Item(j).Init(_1.get_Item(j));
				m_leveTabList.get_Item(j).EventOnButtonClick += OnLevelTabItemClick;
			}
			else
			{
				m_leveTabList.get_Item(j).SetActiveSafely(_1: false);
			}
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		if (iLBOperationalActivityBase != null)
		{
			string arg = iLBOperationalActivityBase._0024FCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			string arg2 = iLBOperationalActivityBase._0024gCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			m_timeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), arg, arg2));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityEnded));
		}
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_JiuruCompanion, _1);
		m_equipSeparatorChuanGongObj.SetActiveSafely(equipSeparatorTypeInfoByActivity != null && equipSeparatorTypeInfoByActivity.CharKongFu > 0);
	}

	public void UpdatePanel(int _1, int _1)
	{
		foreach (JiuRuCompanionLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.UpdateItem(_1, _1);
		}
		foreach (JiuRuCompanionLevelTabItemUIController leveTab in m_leveTabList)
		{
			leveTab.RefreshItem(_1);
		}
		foreach (JiuRuCompanionRewardItemUIController rewardItem in m_rewardItemList)
		{
			rewardItem.UpdateItem(_1, _1);
		}
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024Ktd();
		m_resetButton.SetActiveSafely(dictionary.Count > 0);
	}

	private void OnLevelTabItemClick(int _1)
	{
		if (EventOnLevelTabItemClick != null)
		{
			EventOnLevelTabItemClick(_1);
		}
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1);
		}
	}
}
