using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSTreasureCardUIController : UIControllerBase
{
	public XYSTreasureCardUITask m_treasureCardUITask;

	private TreasureToggleType m_toggleType;

	private List<XYSTreasureCardItemUIController> m_treasureUIControllers = new List<XYSTreasureCardItemUIController>();

	private XYSTreasureItem m_currentTreasureItem;

	private List<XYSTreasureItem> m_treasureItemCache;

	[AutoBind("./Margin/ItemInfoPanel/Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_treasureDestext;

	[AutoBind("./Margin/ItemInfoPanel/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_treasureNameText;

	[AutoBind("./Margin/ItemInfoPanel/Detail/StoryText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_treasureStoryText;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_treasureImage;

	[AutoBind("./Margin/ItemInfoPanel/Detail/PathGroup/UnLockGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_treasureUnlockText;

	[AutoBind("./Margin/ItemListPanel/OrderButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_orderButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleGroup m_toggleGroup;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/ConsumeToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_allTreasureToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/PieceToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_ownedTreasureToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/SoulToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_unOwnTreasureToggle;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollViewContent;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_treasureItemRootTemplate;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_treasureUIStateController;

	[AutoBind("./Margin/ItemListPanel/OrderButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_orderBtnUIStateController;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_treasurePool;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTeplateRoot;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_itemListScrollView;

	[AutoBind("./Margin/ItemInfoPanel/Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_descScrollView;

	[AutoBind("./Margin/ItemInfoPanel/Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_detailViewUIStateController;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_detailItemImageUIstateController;

	[AutoBind("./Margin/ItemInfoPanel/Detail/PathGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lockStateUIStateController;

	[AutoBind("./Margin/ItemInfoPanel/Detail/NameText/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityUIStateController;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_pointList;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/LeftPatternList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPatternList;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/RightPatternList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPatternList;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/ItemRoot/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_piontImage;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/PatternRoot/PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_patternImage;

	public UIProcess CreateOrderBtnUpUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_orderBtnUIStateController, "UP", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateOrderBtnDownUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_orderBtnUIStateController, "Down", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(TreasureToggleType p1, List<XYSTreasureItem> p2, bool p3, XYSTreasureItem p4)
	{
		m_toggleType = p1;
		m_treasureItemCache = p2;
		m_currentTreasureItem = p4;
		UpdateTreasureItemOrder(p3);
		ToggleUpdate();
		UpdateTreasureListUI();
		SetTreasureDetailView();
	}

	public void ResetScrollViewToTop()
	{
		m_itemListScrollView.normalizedPosition = Vector2.one;
	}

	public new void Clear()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		InitScrollPattern();
	}

	private void UpdateTreasureListUI()
	{
		if (m_treasureItemCache.Count > 0 && m_currentTreasureItem.m_treasureItemConfigId == 0)
		{
			m_currentTreasureItem = m_treasureItemCache.get_Item(0);
		}
		int num = 20;
		int num2 = ((m_treasureItemCache.Count >= num) ? m_treasureItemCache.Count : num);
		num2 += 4 - num2 % 4;
		m_itemListScrollView.totalCount = num2;
		if (m_currentTreasureItem.m_treasureItemConfigId != 0 && m_currentTreasureItem.m_treasureItemConfigId != m_treasureItemCache.get_Item(0).m_treasureItemConfigId && m_treasureItemCache.Count != 0)
		{
			Vector2 normalizedPosition = m_itemListScrollView.normalizedPosition;
			m_itemListScrollView.RefillCells(m_itemListScrollView.StartItemIndex + 4);
			m_itemListScrollView.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_itemListScrollView.RefillCells();
		}
		_ = m_currentTreasureItem.m_treasureItemConfigId;
		foreach (XYSTreasureCardItemUIController treasureUIController in m_treasureUIControllers)
		{
			treasureUIController.SetSelectImage(p1: false);
		}
		if (m_currentTreasureItem.m_treasureItemConfigId == 0)
		{
			SetSelectIcon(null);
		}
		else
		{
			foreach (XYSTreasureCardItemUIController treasureUIController2 in m_treasureUIControllers)
			{
				if (treasureUIController2.m_treasureItem.m_treasureItemConfigId == m_currentTreasureItem.m_treasureItemConfigId)
				{
					SetSelectIcon(treasureUIController2);
					break;
				}
			}
		}
		UpdatePointScrollViewRect();
		UpdatePatternScrollViewRect();
	}

	private void UpdatePointScrollViewRect()
	{
	}

	private void UpdatePatternScrollViewRect()
	{
	}

	private void SetTreasureDetailView()
	{
		if (m_currentTreasureItem.m_treasureItemConfigId == 0)
		{
			m_treasureUIStateController.SetToUIStateExtra("Show1");
			return;
		}
		if (!m_treasureUIStateController.CheckCurrentUIState("Show"))
		{
			m_treasureUIStateController.SetToUIStateExtra("Show");
		}
		m_descScrollView.normalizedPosition = Vector2.one;
		m_treasureNameText.text = m_currentTreasureItem.TreasureName;
		m_treasureDestext.text = m_currentTreasureItem.TreasureDes;
		m_treasureStoryText.text = m_currentTreasureItem.TreasureStory;
		RepeatedField<int> unlockConds = m_currentTreasureItem.m_treasureConfig.UnlockConds;
		if (unlockConds != null && unlockConds.Count >= 1)
		{
			string text = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardUnlockCondInfo(unlockConds.get_Item(0)).UnlockDescriptStrKey);
			m_treasureUnlockText.text = text;
		}
		else
		{
			m_treasureUnlockText.text = "";
		}
		m_treasureImage.sprite = m_currentTreasureItem.TreasureIconImage;
		if (m_currentTreasureItem.m_isOwn)
		{
			m_detailItemImageUIstateController.SetToUIStateExtra("Normal");
			m_lockStateUIStateController.SetToUIStateExtra("Unlock");
		}
		else
		{
			m_detailItemImageUIstateController.SetToUIStateExtra("Dark");
			m_lockStateUIStateController.SetToUIStateExtra("GetPath");
		}
		UpdateQualityImageByRarity(m_currentTreasureItem.m_treasureConfig.Rarity);
	}

	private void UpdateTreasureItemOrder(bool p1)
	{
		m_treasureItemCache.Sort((XYSTreasureItem xYSTreasureItem, XYSTreasureItem xYSTreasureItem2) =>
		{
			int num = 0;
			int num2 = 0;
			num = ((xYSTreasureItem.m_isOwn != xYSTreasureItem2.m_isOwn) ? (xYSTreasureItem.m_isOwn ? (-2) : 2) : 0);
			num2 = ((xYSTreasureItem.m_treasureItemConfigId > xYSTreasureItem2.m_treasureItemConfigId) ? (-1) : ((xYSTreasureItem.m_treasureItemConfigId < xYSTreasureItem2.m_treasureItemConfigId) ? 1 : 0));
			num2 = (p1 ? num2 : (-num2));
			return num2 + num;
		});
	}

	private void InitLoopScrollViewRect()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/MagicItemIconUIPrefab.prefab"));
		GameObjectUtility.AddControllerToGameObject<XYSTreasureCardItemUIController>(gameObject);
		gameObject.transform.SetParent(m_itemTeplateRoot.transform, worldPositionStays: false);
		m_treasurePool.GetPoolInfoByName("treasureItem").prefab = gameObject;
		m_treasurePool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_treasurePool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		XYSTreasureCardItemUIController ctrl = p2.GetComponent<XYSTreasureCardItemUIController>();
		ctrl.Init();
		ctrl.m_treasureIconBtn.OnClick.RemoveAllListeners();
		ctrl.m_treasureIconBtn.OnClick.AddListener(() =>
		{
			OnTreasureIconClick(ctrl);
		});
		ctrl.RegisterItemNeedFillEvent(OnTreasureIconNeedFill);
		m_treasureUIControllers.Add(ctrl);
	}

	private void SetSelectIcon(XYSTreasureCardItemUIController p1)
	{
		foreach (XYSTreasureCardItemUIController treasureUIController in m_treasureUIControllers)
		{
			treasureUIController.SetSelectImage(p1: false);
		}
		if (p1 != null)
		{
			p1.SetSelectImage(p1: true);
			m_currentTreasureItem = p1.m_treasureItem;
			m_treasureCardUITask.m_currentTreasureItem = m_currentTreasureItem;
		}
		else
		{
			m_currentTreasureItem = default;
		}
		SetTreasureDetailView();
	}

	private void OnTreasureIconClick(UIControllerBase p1)
	{
		XYSTreasureCardItemUIController xYSTreasureCardItemUIController = p1 as XYSTreasureCardItemUIController;
		if (!(xYSTreasureCardItemUIController == null) && xYSTreasureCardItemUIController.m_treasureItem.m_treasureItemConfigId != 0 && m_currentTreasureItem.m_treasureItemConfigId != xYSTreasureCardItemUIController.m_treasureItem.m_treasureItemConfigId)
		{
			SetSelectIcon(xYSTreasureCardItemUIController);
		}
	}

	private void OnTreasureIconNeedFill(UIControllerBase p1)
	{
		XYSTreasureCardItemUIController xYSTreasureCardItemUIController = p1 as XYSTreasureCardItemUIController;
		if (xYSTreasureCardItemUIController == null)
		{
			Debug.LogError("法宝IconUIController不存在！");
			return;
		}
		int itemIndex = xYSTreasureCardItemUIController.m_scrollItemCtrl.ItemIndex;
		if (itemIndex < m_treasureItemCache.Count)
		{
			XYSTreasureItem treasureInfo = m_treasureItemCache.get_Item(itemIndex);
			xYSTreasureCardItemUIController.SetTreasureInfo(treasureInfo);
			xYSTreasureCardItemUIController.SetSelectImage(m_currentTreasureItem.m_treasureItemConfigId == m_treasureItemCache.get_Item(itemIndex).m_treasureItemConfigId);
			if (!m_treasureUIControllers.Contains(xYSTreasureCardItemUIController))
			{
				m_treasureUIControllers.Add(xYSTreasureCardItemUIController);
			}
		}
		else
		{
			xYSTreasureCardItemUIController.SetEmptyItem(p1: false);
		}
	}

	private void ToggleUpdate()
	{
		m_allTreasureToggle.group = m_toggleGroup;
		m_ownedTreasureToggle.group = m_toggleGroup;
		m_unOwnTreasureToggle.group = m_toggleGroup;
		switch (m_toggleType)
		{
		case TreasureToggleType.AllTreasure:
			m_allTreasureToggle.isOn = true;
			break;
		case TreasureToggleType.OwnedTreasure:
			m_ownedTreasureToggle.isOn = true;
			break;
		case TreasureToggleType.UnOwnTreasure:
			m_unOwnTreasureToggle.isOn = true;
			break;
		}
	}

	private void UpdateQualityImageByRarity(int p1)
	{
		switch (p1)
		{
		case 1:
			m_qualityUIStateController.SetToUIStateExtra("R");
			break;
		case 2:
			m_qualityUIStateController.SetToUIStateExtra("SR");
			break;
		default:
			m_qualityUIStateController.SetToUIStateExtra("SSR");
			break;
		}
	}

	private void InitScrollPattern()
	{
		for (int i = 0; i < 8; i++)
		{
			Object.Instantiate(m_patternImage, m_leftPatternList.transform);
			Object.Instantiate(m_patternImage, m_rightPatternList.transform);
		}
		for (int j = 0; j < 27; j++)
		{
			Object.Instantiate(m_piontImage, m_pointList.transform);
		}
	}
}
