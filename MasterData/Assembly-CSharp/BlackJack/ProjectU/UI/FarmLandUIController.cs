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

	public void UpdateBubbleStatus(PlantHomeBuilding p1, int p2)
	{
		m_landIndex = p2;
		LandStateType landState = p1.GetLandState(p2, GameStaticVar.gamePlayer._0024PUd());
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
			PlantSeedEventInfo currTimeSeedEvent = p1.GetCurrTimeSeedEvent(p2, GameStaticVar.gamePlayer._0024PUd());
			if (currTimeSeedEvent != null && !currTimeSeedEvent.IsComplete)
			{
				Debug.LogWarningFormat("seedEventId : {0}, seedEventStartTime: {1}, seedEventEndTime: {2}, landIndex : {3}", currTimeSeedEvent.EventId, currTimeSeedEvent.StartTime, currTimeSeedEvent.EndTime, m_landIndex);
				Debug.LogWarning(GameStaticVar.gamePlayer._0024PUd());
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
			m_bubbleState.SetToUIStateExtra(text, p2: false, p3: false);
		}
	}

	public void UpdateLandContent(PlantInfo p1)
	{
		if (p1 != null)
		{
			m_landIndex = p1.Index;
			ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1.SeedId);
			Sprite sprite;
			int num;
			if (configDataHomeSeedInfo.SeedItemID == 0)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataHomeSeedInfo.Produce.get_Item(0).ItemId);
				List<ItemInfo> list = GameStaticVar.gamePlayer._0024dCe(p1.Index, p1.SeedId);
				sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
				num = list.get_Item(0).Count;
			}
			else
			{
				RepeatedField<int> constantDropIds = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataHomeSeedInfo.Produce2).ConstantDropIds;
				ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropIds.get_Item(0)).DropRewards.get_Item(0);
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				List<ItemInfo> list2 = GameStaticVar.gamePlayer._0024dCe(p1.Index, p1.SeedId);
				sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
				num = ((list2.Count == 0) ? itemInfo.Count : list2.get_Item(0).Count);
			}
			m_airCropIcon.sprite = sprite;
			m_harvestText.text = num.ToString();
			m_progressIconImage.sprite = sprite;
			UpdateLandGrowingStatus(p1);
			UpdateProgress(p1);
		}
	}

	public void UpdateProgress(PlantInfo p1)
	{
		TimeSpan timeSpan = p1.GetRipenTime() - GameStaticVar.gamePlayer._0024PUd();
		int completeTime = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1.SeedId).CompleteTime;
		m_progress.fillAmount = (float)(1.0 - timeSpan.TotalSeconds / (double)completeTime);
	}

	public void UpdateLandGrowingStatus(PlantInfo p1)
	{
		DateTime p2 = GameStaticVar.gamePlayer._0024PUd();
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1.SeedId);
		float num = (float)configDataHomeSeedInfo.Percentage / 100f * (float)configDataHomeSeedInfo.CompleteTime;
		double totalSeconds = (p1.GetRipenTime() - GameStaticVar.gamePlayer._0024PUd()).TotalSeconds;
		if (totalSeconds >= (double)((float)configDataHomeSeedInfo.CompleteTime - num) && totalSeconds > 0.0)
		{
			UpdateSoilStatusByType(configDataHomeSeedInfo);
		}
		else if (p1.IsRipe(p2))
		{
			UpdateHarvestStatusByType(configDataHomeSeedInfo);
		}
		else
		{
			UpdateSeedingStatusByType(configDataHomeSeedInfo);
		}
	}

	private void UpdateSoilStatusByType(ConfigDataHomeSeedInfo p1)
	{
		string p2 = string.Empty;
		switch (p1.SeedType)
		{
		case SeedType.SeedType_Root:
			p2 = "JustSeedRoot";
			SetPlantImage(m_soilRootImage, p1.SoilIcon);
			break;
		case SeedType.SeedType_Tree:
			p2 = "JustSeedTree";
			break;
		case SeedType.SeedType_Vine:
			p2 = "JustSeedVines";
			break;
		}
		m_mainState.SetToUIStateExtra(p2, p2: false, p3: false);
	}

	private void UpdateSeedingStatusByType(ConfigDataHomeSeedInfo p1)
	{
		string p2 = string.Empty;
		switch (p1.SeedType)
		{
		case SeedType.SeedType_Root:
			p2 = "SeedlingRoot";
			SetPlantImage(m_seedingRootImage, p1.SeedingIcon);
			break;
		case SeedType.SeedType_Tree:
			p2 = "SeedlingTree";
			break;
		case SeedType.SeedType_Vine:
			p2 = "SeedlingVines";
			break;
		}
		m_mainState.SetToUIStateExtra(p2, p2: false, p3: false);
	}

	private void UpdateHarvestStatusByType(ConfigDataHomeSeedInfo p1)
	{
		string p2 = string.Empty;
		switch (p1.SeedType)
		{
		case SeedType.SeedType_Root:
			p2 = "HarvestRoot";
			SetPlantImage(m_rootHarvestImage, p1.RipeIcon);
			break;
		case SeedType.SeedType_Tree:
			p2 = "HarvestTree";
			SetPlantImage(m_treeHarvestImage, p1.RipeIcon);
			break;
		case SeedType.SeedType_Vine:
			p2 = "HarvestVines";
			SetPlantImage(m_vineHarvestImage, p1.RipeIcon);
			break;
		}
		m_mainState.SetToUIStateExtra(p2, p2: false, p3: false);
	}

	public void DisplayYieldUp(int p1)
	{
		ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(p1);
		m_yieldUpText.text = $"+{configDataHomeSeedEventInfo.ProduceFix}%";
		m_yieldUpState.SetToUIStateExtra("Show");
	}

	public void DisplayHarvestMessage(BagItem p1)
	{
		m_cropAmountText.text = p1.m_count.ToString();
		m_cropImageIcon.sprite = AssetUtility.GetSprite(p1.ItemConfig.ItemIcon);
		m_harvestRemindState.SetToUIStateExtra("Show");
	}

	private void SetPlantImage(Image p1, string p2)
	{
		if (m_cachedImages.ContainsKey(p2))
		{
			p1.sprite = m_cachedImages.get_Item(p2);
		}
		else
		{
			Sprite value = (p1.sprite = AssetUtility.GetSprite(p2));
			m_cachedImages.set_Item(p2, value);
		}
		p1.SetNativeSize();
	}

	private void SetSeedEventSpine(int p1)
	{
		if (m_seedEventSpineDummy.GetChildren().Count() != 1)
		{
			ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(p1);
			GameObject p2 = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataHomeSeedEventInfo.EventSpinePath);
			m_spineInstance = GameObjectInstanteUtil.Instantiate(p2, m_seedEventSpineDummy.transform);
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
