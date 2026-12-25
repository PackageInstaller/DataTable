using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FarmUIController : UIControllerBase
{
	private int m_pageIndex;

	private static readonly int maxPageIndex = FarmUtility.s_maxPageIndex;

	private static readonly int numberPerPage = FarmUtility.s_numberPerPage;

	private PlantHomeBuilding m_plantBuilding;

	private GameObjectPool<FarmLandUIController> m_landPool = new GameObjectPool<FarmLandUIController>();

	private FarmSowSeedPopUpUIController m_seedListCtrl;

	private FarmPlantTimeDisplayUIController m_remainTimeCtrl;

	private Camera m_canvasCamera;

	private Transform m_canvasTransform;

	private List<GameObject> m_dummyList = new List<GameObject>();

	private static Dictionary<int, int> s_numberLandsToLevelDict = new Dictionary<int, int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detaill/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./Detaill/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./Detaill/HarvestButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_harvestButton;

	[AutoBind("./Detaill/HarvestButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_harvestAllButtonState;

	[AutoBind("./Detaill/FarmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_plantAllButton;

	[AutoBind("./Detaill/FarmButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_plantAllButtonState;

	[AutoBind("./Detaill/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detaill/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_landTemplate;

	[AutoBind("./Detaill/Content/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./Detaill/Content/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./Detaill/Content/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./Detaill/Content/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy4;

	[AutoBind("./Detaill/Content/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy5;

	[AutoBind("./Detaill/ArrowGroup/ImageRight", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_rightArror;

	[AutoBind("./Detaill/ArrowGroup/ImageLeft", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_leftArror;

	[AutoBind("./TipLittle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_timeTip;

	[AutoBind("./TipBig", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_plantTip;

	[AutoBind("./ButtonDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonDummy;

	public event Action<int, int> EventOnConfirmPlantClicked;

	public event Action<int> EventOnPlantAllLandWithOneSeed;

	public event Action<int> EventOnHarvestCropButtonClicked;

	public event Action<int> EventOnCancelPlantSeedButtonClicked;

	public event Action<int, int> EventOnFertilizeSeedButtonClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_landPool.Setup(m_landTemplate, null);
		m_landTemplate.SetActiveSafely(p2: false);
		m_seedListCtrl = GameObjectUtility.AddControllerToGameObject<FarmSowSeedPopUpUIController>(m_plantTip);
		m_seedListCtrl.EventOnConfirmPlantSeed += OnPlantSeedConfirm;
		m_seedListCtrl.EventOnPlantAllLandWithOneSeed += OnPlantAllLandWithOneSeed;
		m_remainTimeCtrl = GameObjectUtility.AddControllerToGameObject<FarmPlantTimeDisplayUIController>(m_timeTip);
		m_remainTimeCtrl.EventOnGiveUpPlantSeed += OnGiveUpPlantSeed;
		m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		m_canvasTransform = gameObject.GetComponentInParent<Canvas>().transform;
		m_dummyList.Add(m_itemDummy1);
		m_dummyList.Add(m_itemDummy2);
		m_dummyList.Add(m_itemDummy3);
		m_dummyList.Add(m_itemDummy4);
		m_dummyList.Add(m_itemDummy5);
		Dictionary<int, ConfigDataHomeBuildingPlantLevelInfo> allConfigDataHomeBuildingPlantLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingPlantLevelInfo();
		List<ConfigDataHomeBuildingPlantLevelInfo> list = new List<ConfigDataHomeBuildingPlantLevelInfo>();
		foreach (KeyValuePair<int, ConfigDataHomeBuildingPlantLevelInfo> item in allConfigDataHomeBuildingPlantLevelInfo)
		{
			list.Add(item.Value);
		}
		for (int i = 1; i < list.Count; i++)
		{
			int iD = list.get_Item(i).ID;
			int unlockLandCount = list.get_Item(i).UnlockLandCount;
			int unlockLandCount2 = list.get_Item(i - 1).UnlockLandCount;
			if (unlockLandCount - unlockLandCount2 >= 1)
			{
				for (int num = unlockLandCount; num > unlockLandCount2; num--)
				{
					s_numberLandsToLevelDict.set_Item(num, iD);
				}
			}
		}
		m_leftArror.onClick.AddListener(() =>
		{
			if (m_pageIndex != 0)
			{
				m_pageIndex--;
				UpdateView(m_plantBuilding);
			}
		});
		m_rightArror.onClick.AddListener(() =>
		{
			if (m_pageIndex != maxPageIndex)
			{
				m_pageIndex++;
				UpdateView(m_plantBuilding);
			}
		});
		m_plantAllButton.onClick.AddListener(() =>
		{
			OnAddSeedButtonClicked(-1, m_plantAllButton.gameObject);
		});
	}

	private void OnPlantAllLandWithOneSeed(int p1)
	{
		if (EventOnPlantAllLandWithOneSeed != null)
		{
			EventOnPlantAllLandWithOneSeed(p1);
		}
	}

	private void OnPlantSeedConfirm(int p1, int p2)
	{
		if (EventOnConfirmPlantClicked != null)
		{
			EventOnConfirmPlantClicked(p1, p2);
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void DisplayCertainLandHarvestRemind(int p1, BagItem p2)
	{
		if (p1 < (m_pageIndex + 1) * numberPerPage && p1 >= m_pageIndex * numberPerPage)
		{
			int index = p1 % numberPerPage;
			m_landPool.GetList().get_Item(index).DisplayHarvestMessage(p2);
		}
	}

	public void UpdateView(PlantHomeBuilding p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_plantBuilding = p1;
		m_landPool.Deactive();
		for (int i = m_pageIndex * numberPerPage; i < (m_pageIndex + 1) * numberPerPage; i++)
		{
			FarmLandUIController farmLandUIController = m_landPool.Allocate(out var p2);
			farmLandUIController.transform.SetParent(m_dummyList.get_Item(i % numberPerPage).transform);
			farmLandUIController.transform.localScale = Vector3.one;
			farmLandUIController.transform.localPosition = Vector3.zero;
			farmLandUIController.UpdateBubbleStatus(p1, i);
			if (p1.GetPlant(i) != null)
			{
				farmLandUIController.UpdateLandContent(p1.GetPlant(i));
			}
			if (p2)
			{
				farmLandUIController.EventOnAddCropButtonClicked += OnAddSeedButtonClicked;
				farmLandUIController.EventOnGrowingBubbleClicked += OnGrowingBubbleClicked;
				farmLandUIController.EventOnRipeBubbleClicked += OnHarvestButtonClicked;
				farmLandUIController.EventOnLockBubbleClicked += OnLockBubbleClicked;
				farmLandUIController.EventOnFertilizeBubbleClicked += OnFertilizeBubbleClicked;
			}
		}
		m_leftArror.SetActiveSafely(p2: true);
		m_rightArror.SetActiveSafely(p2: true);
		if (m_pageIndex == 0)
		{
			m_leftArror.SetActiveSafely(p2: false);
		}
		else if (m_pageIndex == maxPageIndex)
		{
			m_rightArror.SetActiveSafely(p2: false);
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeBuildingPlantLevelInfo(p1.Level).UnlockLandCount < numberPerPage)
		{
			m_leftArror.SetActiveSafely(p2: false);
			m_rightArror.SetActiveSafely(p2: false);
		}
		m_seedListCtrl.UpdateView(p1);
	}

	public void UpdateAllLands(PlantHomeBuilding p1)
	{
		if (m_landPool.GetList().Count != 0)
		{
			List<FarmLandUIController> list = m_landPool.GetList();
			for (int i = m_pageIndex * numberPerPage; i < (m_pageIndex + 1) * numberPerPage; i++)
			{
				int index = i % numberPerPage;
				FarmLandUIController farmLandUIController = list.get_Item(index);
				farmLandUIController.UpdateBubbleStatus(p1, i);
				farmLandUIController.UpdateLandContent(p1.GetPlant(i));
			}
			string p2;
			if (GameStaticVar.gamePlayer._0024FCe())
			{
				p2 = ((!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Ripe)) ? "Normal" : "Remind");
			}
			else
			{
				p2 = "Gray";
			}
			m_harvestAllButtonState.SetToUIStateExtra(p2, p2: false, p3: false);
			string p3;
			if (GameStaticVar.gamePlayer._0024gCe())
			{
				p3 = ((!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Unlock)) ? "Normal" : "Remind");
			}
			else
			{
				p3 = "Gray";
			}
			m_plantAllButtonState.SetToUIStateExtra(p3, p2: false, p3: false);
		}
	}

	public void DisplayCertainLandYieldUp(int p1, int p2)
	{
		int index = p1 % numberPerPage;
		m_landPool.GetList().get_Item(index).DisplayYieldUp(p2);
	}

	public void CloseSeedList()
	{
		m_seedListCtrl.Close();
	}

	public void CloseTimeDisplay()
	{
		m_remainTimeCtrl.Close();
	}

	private void OnAddSeedButtonClicked(int p1, GameObject p2)
	{
		if (p1 == -1 && !GameStaticVar.gamePlayer._0024gCe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip17);
			return;
		}
		if (!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Unlock))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip19);
			return;
		}
		m_seedListCtrl.SetLandIndex(p1);
		m_seedListCtrl.Show(p2, m_canvasCamera, m_canvasTransform);
		m_seedListCtrl.UpdateView(m_plantBuilding);
	}

	private void OnHarvestButtonClicked(int p1)
	{
		if (EventOnHarvestCropButtonClicked != null)
		{
			EventOnHarvestCropButtonClicked(p1);
		}
	}

	private void OnGrowingBubbleClicked(int p1, GameObject p2)
	{
		PlantInfo plant = m_plantBuilding.GetPlant(p1);
		m_remainTimeCtrl.UpdateView(plant);
		m_remainTimeCtrl.Show(p2, m_canvasCamera, m_canvasTransform);
	}

	private void OnGiveUpPlantSeed(int p1)
	{
		if (EventOnCancelPlantSeedButtonClicked != null)
		{
			EventOnCancelPlantSeedButtonClicked(p1);
		}
	}

	private void OnFertilizeBubbleClicked(int p1, int p2)
	{
		PlantSeedEventInfo seedEvent = m_plantBuilding.GetSeedEvent(p1, p2);
		DateTime dateTime = GameStaticVar.gamePlayer._0024PUd();
		Debug.LogWarningFormat("After Clicked : seedEventId : {0}, seedEventStartTime: {1}, seedEventEndTime: {2} landIndex : {3}", p2, seedEvent.StartTime, seedEvent.EndTime, p1);
		Debug.LogWarning(dateTime);
		if (dateTime < seedEvent.StartTime || dateTime > seedEvent.EndTime)
		{
			Debug.LogErrorFormat("SeedEventId: {0} has been out of date", p2);
		}
		else if (seedEvent.IsComplete)
		{
			Debug.LogErrorFormat("SeedEventId: {0} has completed", p2);
		}
		else if (EventOnFertilizeSeedButtonClicked != null)
		{
			EventOnFertilizeSeedButtonClicked(p1, p2);
		}
	}

	private void OnLockBubbleClicked(int p1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip16), s_numberLandsToLevelDict.get_Item(p1 + 1)));
	}
}
