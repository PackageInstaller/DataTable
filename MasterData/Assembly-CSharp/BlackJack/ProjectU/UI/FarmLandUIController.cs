using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FarmLandUIController : UIControllerBase
{
	public Dictionary<string, Sprite> m_cachedImages = new Dictionary<string, Sprite>();

	private int m_landIndex;

	private int m_curSeedEventId;

	private GameObject m_spineInstance;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bubbleState;

	[AutoBind("./BubbleGroup/AirBubble", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_ripeBubble;

	[AutoBind("./BubbleGroup/LockButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_lockBubble;

	[AutoBind("./BubbleGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addBubble;

	[AutoBind("./BubbleGroup/ProgressButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_progressBubble;

	[AutoBind("./BubbleGroup/Fertilize", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_fertilizeBubble;

	[AutoBind("./BubbleGroup/YieldUp", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_yieldUpState;

	[AutoBind("./BubbleGroup/YieldUp/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_yieldUpText;

	[AutoBind("./BubbleGroup/Settlement", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_harvestRemindState;

	[AutoBind("./BubbleGroup/Settlement/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_cropImageIcon;

	[AutoBind("./BubbleGroup/Settlement/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cropAmountText;

	[AutoBind("./BubbleGroup/Fertilize/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seedEventSpineDummy;

	[AutoBind("./BubbleGroup/ProgressButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progressIconImage;

	[AutoBind("./BubbleGroup/AirBubble/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_airCropIcon;

	[AutoBind("./BubbleGroup/AirBubble/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_harvestText;

	[AutoBind("./BubbleGroup/ProgressButton/Progress_Bg/Progress", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progress;

	[AutoBind("./Harvest/HarvestRoot/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rootHarvestImage;

	[AutoBind("./Harvest/HarvestTree/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_treeHarvestImage;

	[AutoBind("./Harvest/HarvestVine/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_vineHarvestImage;

	[AutoBind("./Soil/SoilRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_soilRootImage;

	[AutoBind("./Seedling/SeedingRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_seedingRootImage;

	public event Action<int, GameObject> EventOnAddCropButtonClicked;

	public event Action<int, GameObject> EventOnGrowingBubbleClicked;

	public event Action<int> EventOnRipeBubbleClicked;

	public event Action<int> EventOnLockBubbleClicked;

	public event Action<int, int> EventOnFertilizeBubbleClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addBubble.onClick.AddListener(OnAddButtonClicked);
		m_progressBubble.onClick.AddListener(OnGrowingBubbleClicked);
		m_ripeBubble.onClick.AddListener(OnRipeBubbleClicked);
		m_lockBubble.onClick.AddListener(OnLockBubbleClicked);
		m_fertilizeBubble.onClick.AddListener(OnFertilizeBubbleClicked);
	}

	public void UpdateBubbleStatus(PlantHomeBuilding _1, int _1)
	{
		m_landIndex = _1;
		LandStateType landState = _1.GetLandState(_1, GameStaticVar.gamePlayer._0024Jpd());
		string text = string.Empty;
		switch (landState)
		{
		case LandStateType.Lock:
			text = "Lock";
			m_mainState.SetToUIStateExtra("None");
			break;
		case LandStateType.Unlock:
			text = "Add";
			m_mainState.SetToUIStateExtra("None");
			break;
		case LandStateType.Planting:
		{
			text = "Seedling";
			PlantSeedEventInfo currTimeSeedEvent = _1.GetCurrTimeSeedEvent(_1, GameStaticVar.gamePlayer._0024Jpd());
			if (currTimeSeedEvent != null && !currTimeSeedEvent.IsComplete)
			{
				Debug.LogWarningFormat("seedEventId : {0}, seedEventStartTime: {1}, seedEventEndTime: {2}, landIndex : {3}", currTimeSeedEvent.EventId, currTimeSeedEvent.StartTime, currTimeSeedEvent.EndTime, m_landIndex);
				Debug.LogWarning(GameStaticVar.gamePlayer._0024Jpd());
				m_curSeedEventId = currTimeSeedEvent.EventId;
				SetSeedEventSpine(m_curSeedEventId);
				text = "Fertilize";
			}
			break;
		}
		case LandStateType.Ripe:
			text = "Harvest";
			break;
		}
		if (text != string.Empty)
		{
			m_bubbleState.SetToUIStateExtra(text, false, false);
		}
	}

	public void UpdateLandContent(PlantInfo _1)
	{
		if (_1 != null)
		{
			m_landIndex = _1.Index;
			ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.SeedId);
			Sprite sprite;
			int num;
			if (configDataHomeSeedInfo.SeedItemID == 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataHomeSeedInfo.Produce.get_Item(0).ItemId);
				List<ItemInfo> list = GameStaticVar.gamePlayer._0024JwD(_1.Index, _1.SeedId);
				sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
				num = list.get_Item(0).Count;
			}
			else
			{
				RepeatedField<int> constantDropIds = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataHomeSeedInfo.Produce2).ConstantDropIds;
				ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropIds.get_Item(0)).DropRewards.get_Item(0);
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				List<ItemInfo> list2 = GameStaticVar.gamePlayer._0024JwD(_1.Index, _1.SeedId);
				sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
				num = ((list2.Count == 0) ? itemInfo.Count : list2.get_Item(0).Count);
			}
			m_airCropIcon.sprite = sprite;
			m_harvestText.text = num.ToString();
			m_progressIconImage.sprite = sprite;
			UpdateLandGrowingStatus(_1);
			UpdateProgress(_1);
		}
	}

	public void UpdateProgress(PlantInfo _1)
	{
		TimeSpan timeSpan = _1.GetRipenTime() - GameStaticVar.gamePlayer._0024Jpd();
		int completeTime = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.SeedId).CompleteTime;
		m_progress.fillAmount = (float)(1.0 - timeSpan.TotalSeconds / (double)completeTime);
	}

	public void UpdateLandGrowingStatus(PlantInfo _1)
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1.SeedId);
		float num = (float)configDataHomeSeedInfo.Percentage / 100f * (float)configDataHomeSeedInfo.CompleteTime;
		double totalSeconds = (_1.GetRipenTime() - GameStaticVar.gamePlayer._0024Jpd()).TotalSeconds;
		if (totalSeconds >= (double)((float)configDataHomeSeedInfo.CompleteTime - num) && totalSeconds > 0.0)
		{
			UpdateSoilStatusByType(configDataHomeSeedInfo);
		}
		else if (_1.IsRipe(dateTime))
		{
			UpdateHarvestStatusByType(configDataHomeSeedInfo);
		}
		else
		{
			UpdateSeedingStatusByType(configDataHomeSeedInfo);
		}
	}

	private void UpdateSoilStatusByType(ConfigDataHomeSeedInfo _1)
	{
		string text = string.Empty;
		switch (_1.SeedType)
		{
		case SeedType.SeedType_Root:
			text = "JustSeedRoot";
			SetPlantImage(m_soilRootImage, _1.SoilIcon);
			break;
		case SeedType.SeedType_Tree:
			text = "JustSeedTree";
			break;
		case SeedType.SeedType_Vine:
			text = "JustSeedVines";
			break;
		}
		m_mainState.SetToUIStateExtra(text, false, false);
	}

	private void UpdateSeedingStatusByType(ConfigDataHomeSeedInfo _1)
	{
		string text = string.Empty;
		switch (_1.SeedType)
		{
		case SeedType.SeedType_Root:
			text = "SeedlingRoot";
			SetPlantImage(m_seedingRootImage, _1.SeedingIcon);
			break;
		case SeedType.SeedType_Tree:
			text = "SeedlingTree";
			break;
		case SeedType.SeedType_Vine:
			text = "SeedlingVines";
			break;
		}
		m_mainState.SetToUIStateExtra(text, false, false);
	}

	private void UpdateHarvestStatusByType(ConfigDataHomeSeedInfo _1)
	{
		string text = string.Empty;
		switch (_1.SeedType)
		{
		case SeedType.SeedType_Root:
			text = "HarvestRoot";
			SetPlantImage(m_rootHarvestImage, _1.RipeIcon);
			break;
		case SeedType.SeedType_Tree:
			text = "HarvestTree";
			SetPlantImage(m_treeHarvestImage, _1.RipeIcon);
			break;
		case SeedType.SeedType_Vine:
			text = "HarvestVines";
			SetPlantImage(m_vineHarvestImage, _1.RipeIcon);
			break;
		}
		m_mainState.SetToUIStateExtra(text, false, false);
	}

	public void DisplayYieldUp(int _1)
	{
		ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(_1);
		m_yieldUpText.text = $"+{configDataHomeSeedEventInfo.ProduceFix}%";
		m_yieldUpState.SetToUIStateExtra("Show");
	}

	public void DisplayHarvestMessage(BagItem _1)
	{
		m_cropAmountText.text = _1.m_count.ToString();
		m_cropImageIcon.sprite = AssetUtility.GetSprite(_1.ItemConfig.ItemIcon);
		m_harvestRemindState.SetToUIStateExtra("Show");
	}

	private void SetPlantImage(Image _1, string _1)
	{
		if (m_cachedImages.ContainsKey(_1))
		{
			_1.sprite = m_cachedImages.get_Item(_1);
		}
		else
		{
			Sprite value = (_1.sprite = AssetUtility.GetSprite(_1));
			m_cachedImages.set_Item(_1, value);
		}
		_1.SetNativeSize();
	}

	private void SetSeedEventSpine(int _1)
	{
		if (m_seedEventSpineDummy.GetChildren().Count() != 1)
		{
			ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(_1);
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataHomeSeedEventInfo.EventSpinePath);
			m_spineInstance = GameObjectInstanteUtil.Instantiate(gameObject, m_seedEventSpineDummy.transform);
			m_spineInstance.GetComponent<SpineActor>().Init();
		}
	}

	private void OnAddButtonClicked()
	{
		if (EventOnAddCropButtonClicked != null)
		{
			EventOnAddCropButtonClicked(m_landIndex, gameObject);
		}
	}

	private void OnGrowingBubbleClicked()
	{
		if (EventOnGrowingBubbleClicked != null)
		{
			EventOnGrowingBubbleClicked(m_landIndex, gameObject);
		}
	}

	private void OnRipeBubbleClicked()
	{
		if (EventOnRipeBubbleClicked != null)
		{
			EventOnRipeBubbleClicked(m_landIndex);
		}
	}

	private void OnLockBubbleClicked()
	{
		if (EventOnLockBubbleClicked != null)
		{
			EventOnLockBubbleClicked(m_landIndex);
		}
	}

	private void OnFertilizeBubbleClicked()
	{
		if (EventOnFertilizeBubbleClicked != null)
		{
			EventOnFertilizeBubbleClicked(m_landIndex, m_curSeedEventId);
		}
		UnityEngine.Object.Destroy(m_spineInstance);
	}
}
