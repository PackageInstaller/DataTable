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
		m_landTemplate.SetActiveSafely(_1: false);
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

	private void OnPlantAllLandWithOneSeed(int _1)
	{
		if (EventOnPlantAllLandWithOneSeed != null)
		{
			EventOnPlantAllLandWithOneSeed(_1);
		}
	}

	private void OnPlantSeedConfirm(int _1, int _1)
	{
		if (EventOnConfirmPlantClicked != null)
		{
			EventOnConfirmPlantClicked(_1, _1);
		}
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void DisplayCertainLandHarvestRemind(int _1, BagItem _1)
	{
		if (_1 < (m_pageIndex + 1) * numberPerPage && _1 >= m_pageIndex * numberPerPage)
		{
			int index = _1 % numberPerPage;
			m_landPool.GetList().get_Item(index).DisplayHarvestMessage(_1);
		}
	}

	public void UpdateView(PlantHomeBuilding _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_plantBuilding = _1;
		m_landPool.Deactive();
		for (int i = m_pageIndex * numberPerPage; i < (m_pageIndex + 1) * numberPerPage; i++)
		{
			FarmLandUIController farmLandUIController = m_landPool.Allocate(out var _2);
			farmLandUIController.transform.SetParent(m_dummyList.get_Item(i % numberPerPage).transform);
			farmLandUIController.transform.localScale = Vector3.one;
			farmLandUIController.transform.localPosition = Vector3.zero;
			farmLandUIController.UpdateBubbleStatus(_1, i);
			if (_1.GetPlant(i) != null)
			{
				farmLandUIController.UpdateLandContent(_1.GetPlant(i));
			}
			if (_2)
			{
				farmLandUIController.EventOnAddCropButtonClicked += OnAddSeedButtonClicked;
				farmLandUIController.EventOnGrowingBubbleClicked += OnGrowingBubbleClicked;
				farmLandUIController.EventOnRipeBubbleClicked += OnHarvestButtonClicked;
				farmLandUIController.EventOnLockBubbleClicked += OnLockBubbleClicked;
				farmLandUIController.EventOnFertilizeBubbleClicked += OnFertilizeBubbleClicked;
			}
		}
		m_leftArror.SetActiveSafely(_1: true);
		m_rightArror.SetActiveSafely(_1: true);
		if (m_pageIndex == 0)
		{
			m_leftArror.SetActiveSafely(_1: false);
		}
		else if (m_pageIndex == maxPageIndex)
		{
			m_rightArror.SetActiveSafely(_1: false);
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeBuildingPlantLevelInfo(_1.Level).UnlockLandCount < numberPerPage)
		{
			m_leftArror.SetActiveSafely(_1: false);
			m_rightArror.SetActiveSafely(_1: false);
		}
		m_seedListCtrl.UpdateView(_1);
	}

	public void UpdateAllLands(PlantHomeBuilding _1)
	{
		if (m_landPool.GetList().Count != 0)
		{
			List<FarmLandUIController> list = m_landPool.GetList();
			for (int i = m_pageIndex * numberPerPage; i < (m_pageIndex + 1) * numberPerPage; i++)
			{
				int index = i % numberPerPage;
				FarmLandUIController farmLandUIController = list.get_Item(index);
				farmLandUIController.UpdateBubbleStatus(_1, i);
				farmLandUIController.UpdateLandContent(_1.GetPlant(i));
			}
			string text;
			if (GameStaticVar.gamePlayer._0024DBe())
			{
				text = ((!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Ripe)) ? "Normal" : "Remind");
			}
			else
			{
				text = "Gray";
			}
			m_harvestAllButtonState.SetToUIStateExtra(text, false, false);
			string text2;
			if (GameStaticVar.gamePlayer._0024eBe())
			{
				text2 = ((!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Unlock)) ? "Normal" : "Remind");
			}
			else
			{
				text2 = "Gray";
			}
			m_plantAllButtonState.SetToUIStateExtra(text2, false, false);
		}
	}

	public void DisplayCertainLandYieldUp(int _1, int _1)
	{
		int index = _1 % numberPerPage;
		m_landPool.GetList().get_Item(index).DisplayYieldUp(_1);
	}

	public void CloseSeedList()
	{
		m_seedListCtrl.Close();
	}

	public void CloseTimeDisplay()
	{
		m_remainTimeCtrl.Close();
	}

	private void OnAddSeedButtonClicked(int _1, GameObject _1)
	{
		if (_1 == -1 && !GameStaticVar.gamePlayer._0024eBe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip17);
			return;
		}
		if (!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Unlock))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip19);
			return;
		}
		m_seedListCtrl.SetLandIndex(_1);
		m_seedListCtrl.Show(_1, m_canvasCamera, m_canvasTransform);
		m_seedListCtrl.UpdateView(m_plantBuilding);
	}

	private void OnHarvestButtonClicked(int _1)
	{
		if (EventOnHarvestCropButtonClicked != null)
		{
			EventOnHarvestCropButtonClicked(_1);
		}
	}

	private void OnGrowingBubbleClicked(int _1, GameObject _1)
	{
		PlantInfo plant = m_plantBuilding.GetPlant(_1);
		m_remainTimeCtrl.UpdateView(plant);
		m_remainTimeCtrl.Show(_1, m_canvasCamera, m_canvasTransform);
	}

	private void OnGiveUpPlantSeed(int _1)
	{
		if (EventOnCancelPlantSeedButtonClicked != null)
		{
			EventOnCancelPlantSeedButtonClicked(_1);
		}
	}

	private void OnFertilizeBubbleClicked(int _1, int _1)
	{
		PlantSeedEventInfo seedEvent = m_plantBuilding.GetSeedEvent(_1, _1);
		DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
		Debug.LogWarningFormat("After Clicked : seedEventId : {0}, seedEventStartTime: {1}, seedEventEndTime: {2} landIndex : {3}", _1, seedEvent.StartTime, seedEvent.EndTime, _1);
		Debug.LogWarning(dateTime);
		if (dateTime < seedEvent.StartTime || dateTime > seedEvent.EndTime)
		{
			Debug.LogErrorFormat("SeedEventId: {0} has been out of date", _1);
		}
		else if (seedEvent.IsComplete)
		{
			Debug.LogErrorFormat("SeedEventId: {0} has completed", _1);
		}
		else if (EventOnFertilizeSeedButtonClicked != null)
		{
			EventOnFertilizeSeedButtonClicked(_1, _1);
		}
	}

	private void OnLockBubbleClicked(int _1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTip16), s_numberLandsToLevelDict.get_Item(_1 + 1)));
	}
}
