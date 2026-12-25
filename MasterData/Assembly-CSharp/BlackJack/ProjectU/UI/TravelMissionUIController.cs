using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelMissionUIController : UIControllerBase
{
	private GameObjectPool<TravelMissionActiveItemUIController> m_activeItemPool = new GameObjectPool<TravelMissionActiveItemUIController>();

	private List<TravelMissionActiveItemUIController> m_activeItemList = new List<TravelMissionActiveItemUIController>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList;

	private List<ConfigDataMissionInfo> m_completedMissionList;

	private int m_maxActiveNum;

	private int m_curActiveNum;

	private const string PoolName = "MissonItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/BackButton/ListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickMenuBtn;

	[AutoBind("./Root/PanelTitle/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/MiddleGroup/TimeGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeTip;

	[AutoBind("./Root/MiddleGroup/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTime;

	[AutoBind("./Root/MiddleGroup/Panel/TaskScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/MiddleGroup/Panel/TaskScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	[AutoBind("./Root/MiddleGroup/Panel/TaskScrollView/Prefab/ItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_missionItemObj;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ValueGroup/Value02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxActiveText;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ValueGroup/Value01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curActiveText;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/BarGroup/Bar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_activeProcessImage;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ItemRoot/ItmeGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_activeRewardObj;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activeRewardRoot;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_activeGroup;

	[AutoBind("./Root/MiddleGroup/Panel/UpGroup/ValueGroup/Fx_Glow", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeEffectCtrl;

	public event Action<UIControllerBase> EventOnMissionGetRewardButtonClick;

	public event Action<int> EventOnMissionGotoButtonClick;

	public event Action<int, GameObject> EventOnActiveItemButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<TravelMissionActiveItemUIController>(m_activeRewardObj);
		m_activeItemPool.Setup(m_activeRewardObj, m_activeRewardRoot);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_missionItemObj);
		GameObjectUtility.AddControllerToGameObject<TravelMissionItemUIController>(m_missionItemObj);
		m_easyObjectPool.GetPoolInfoByName("MissonItem").prefab = m_missionItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("MissonItem" != p1))
		{
			TravelMissionItemUIController component = p2.GetComponent<TravelMissionItemUIController>();
			component.Init(p1: false);
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnGetMissionReward = (Action<UIControllerBase>)Delegate.Combine(component.EventOnGetMissionReward, new Action<UIControllerBase>(OnMissionGetRewardButtonClick));
			component.EventOnGotoButtonClick = (Action<int>)Delegate.Combine(component.EventOnGotoButtonClick, new Action<int>(OnMissionGotoButtonClick));
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitActiveTask()
	{
		m_maxActiveNum = 0;
		m_activeItemList.Clear();
		m_activeItemPool.Deactive();
		foreach (ConfigDataSouShenActiveTaskRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataSouShenActiveTaskRewardInfo().Values)
		{
			bool p = false;
			TravelMissionActiveItemUIController travelMissionActiveItemUIController = m_activeItemPool.Allocate(out p);
			if (p)
			{
				travelMissionActiveItemUIController.Init();
				travelMissionActiveItemUIController.EventOnButtonClick += OnActiveItemButtonClick;
			}
			travelMissionActiveItemUIController.UpdateItem(value.ID);
			m_activeItemList.Add(travelMissionActiveItemUIController);
			if (m_maxActiveNum < value.ActiveNum)
			{
				m_maxActiveNum = value.ActiveNum;
			}
		}
		foreach (TravelMissionActiveItemUIController activeItem in m_activeItemList)
		{
			activeItem.UpdatePos(m_maxActiveNum);
		}
	}

	public void UpdateActiveTask(int p1, int p2)
	{
		m_curActiveNum = p2;
		foreach (TravelMissionActiveItemUIController activeItem in m_activeItemList)
		{
			activeItem.RefreshItem(p1, p2);
		}
		m_activeProcessImage.fillAmount = (float)p2 * 1f / (float)m_maxActiveNum;
		m_maxActiveText.SetTextSafely(m_maxActiveNum);
		m_curActiveText.SetTextSafely(p2);
	}

	public void UpdateTime(DateTime p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (p1 > currServerTime)
		{
			m_timeTip.SetActiveSafely(p2: true);
			m_remainTime.SetTextSafely(UIUtility.TimeSpanToString(p1 - currServerTime));
		}
		else
		{
			m_timeTip.SetActiveSafely(p2: false);
			m_remainTime.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded));
		}
	}

	public void UpdateMissionList(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2, bool p3)
	{
		m_processingMissionList = p1;
		m_completedMissionList = p2;
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells((!p3) ? m_scrollRect.StartItemIndex : 0, p3);
	}

	public void PlayGetEffect(UIControllerBase p1, Action p2, int p3 = -1, int p4 = -1)
	{
		m_activeEffectCtrl.SetToUIStateExtra("Show");
		TravelMissionItemUIController travelMissionItemUIController = p1 as TravelMissionItemUIController;
		if (travelMissionItemUIController != null)
		{
			travelMissionItemUIController.PlayGetEffect(m_activeGroup, p2);
		}
		StartCoroutine(PlayProgressGrowEffect((p3 < 0) ? m_curActiveNum : p3, (p4 < 0) ? GameStaticVar.gamePlayer._0024JCD() : p4));
	}

	private IEnumerator PlayProgressGrowEffect(int p1, int p2)
	{
		float totalTime = 1f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Lerp(p1, p2, time);
			m_activeProcessImage.fillAmount = num * 1f / (float)m_maxActiveNum;
			m_curActiveText.SetTextSafely((int)num);
			yield return null;
		}
		m_curActiveText.SetTextSafely(p2);
		m_activeProcessImage.fillAmount = (float)p2 * 1f / (float)m_maxActiveNum;
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		TravelMissionItemUIController travelMissionItemUIController = p1 as TravelMissionItemUIController;
		if (!(travelMissionItemUIController == null))
		{
			int index = travelMissionItemUIController.GetIndex();
			int count = m_processingMissionList.Count;
			if (index >= count)
			{
				travelMissionItemUIController.UpdateItem(m_completedMissionList.get_Item(index - count));
			}
			else
			{
				travelMissionItemUIController.UpdateItem(m_processingMissionList.get_Item(index));
			}
		}
	}

	private void OnMissionGetRewardButtonClick(UIControllerBase p1)
	{
		if (EventOnMissionGetRewardButtonClick != null)
		{
			EventOnMissionGetRewardButtonClick(p1);
		}
	}

	private void OnMissionGotoButtonClick(int p1)
	{
		if (EventOnMissionGotoButtonClick != null)
		{
			EventOnMissionGotoButtonClick(p1);
		}
	}

	private void OnActiveItemButtonClick(int p1, GameObject p2)
	{
		if (EventOnActiveItemButtonClick != null)
		{
			EventOnActiveItemButtonClick(p1, p2);
		}
	}
}
