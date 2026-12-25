using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyOneGradeUIController : UIControllerBase
{
	public int m_minLevel;

	public int m_curLevel;

	public int m_maxLevel;

	private int m_charId;

	private CharacterStargazingStepInfo m_stepInfo;

	private ConfigDataCharacterStargazingStepInfo m_confStepInfo;

	public StaticActor m_actor;

	public List<ItemInfo> m_confItems = new List<ItemInfo>();

	public List<PropertyShow> m_curProp = new List<PropertyShow>();

	public PropertiesCalculaterNoCache m_propertiesCalculater = new PropertiesCalculaterNoCache();

	private GameObjectPool<DestinyOneGradeMatItemUIController> m_itemPool = new GameObjectPool<DestinyOneGradeMatItemUIController>();

	private List<DestinyOneGradePropItemUIController> m_propItemCtrlLst = new List<DestinyOneGradePropItemUIController>();

	public OneKeyCompletionView m_oneKeyCompletionView;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CostListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/CostListScrollView/Viewport/Content/CostGroup0", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_costGroup0;

	[AutoBind("./Detail/UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upGroup;

	[AutoBind("./Detail/UpGroup/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_defaultIcon;

	[AutoBind("./Detail/UpGroup/PropertyGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusButton;

	[AutoBind("./Detail/UpGroup/PropertyGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Detail/UpGroup/PropertyGroup/SlideGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slideGroup;

	[AutoBind("./Detail/UpGroup/PropertyGroup/SlideGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./Detail/UpGroup/PropertyGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/UpGroup/PropertyGroup/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup1;

	[AutoBind("./Detail/UpGroup/PropertyGroup/ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup2;

	[AutoBind("./Detail/UpGroup/SideIcon/AmountGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_amountGroup;

	[AutoBind("./Detail/UpGroup/SideIcon/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLevelText;

	[AutoBind("./Detail/UpGroup/SideIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/UpGroup/SideIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sideIcon;

	[AutoBind("./Detail/UpGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_group;

	[AutoBind("./Detail/UpGroup/Group/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/UpGroup/Group/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Detail/UpGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneKeyCompletionGameObject;

	public event Action OnEquipChg;

	public event Action<ItemType, int, int> OnItemPath;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, CharacterStargazingStepInfo p2, bool p3 = true)
	{
		m_charId = p1;
		m_actor = GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
		m_stepInfo = p2;
		m_confStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(m_stepInfo.StepId);
		if (p3)
		{
			InitLevel();
		}
		ShowInternal();
	}

	public void CleanCache()
	{
		m_minLevel = 0;
		m_maxLevel = 0;
		m_curLevel = 0;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_costGroup0.gameObject, m_content);
		m_costGroup0.SetActiveSafely(p2: false);
		m_minusButton.onClick.AddListener(OnMinusClick);
		m_addButton.onClick.AddListener(OnAddClick);
		m_slider.onValueChanged.AddListener(OnProgressCb);
		EventTriggerDragListener eventTriggerDragListener = m_slider.gameObject.AddComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener != null)
		{
			eventTriggerDragListener.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnSliderEndDrag));
		}
		DestinyOneGradePropItemUIController item = GameObjectUtility.AddControllerToGameObject<DestinyOneGradePropItemUIController>(m_itemGroup1);
		m_propItemCtrlLst.Add(item);
		item = GameObjectUtility.AddControllerToGameObject<DestinyOneGradePropItemUIController>(m_itemGroup2);
		m_propItemCtrlLst.Add(item);
		m_oneKeyCompletionView = GameObjectUtility.AddControllerToGameObject<OneKeyCompletionView>(m_oneKeyCompletionGameObject);
	}

	private void InitLevel()
	{
		int p = 0;
		m_minLevel = m_stepInfo.Level;
		m_curLevel = m_minLevel;
		for (int i = m_stepInfo.Level + 1; i <= m_confStepInfo.LevelNum && GameStaticVar.gamePlayer._0024hOD(m_charId, m_stepInfo.StepId, i, out p); i++)
		{
			m_curLevel = i;
		}
		m_maxLevel = ((m_confStepInfo.LevelNum <= 0) ? 1 : m_confStepInfo.LevelNum);
		if (m_maxLevel <= 1)
		{
			m_curLevel = m_maxLevel;
		}
	}

	private void ShowInternal()
	{
		Debug.Log("m_confStepInfo name " + m_confStepInfo.Name);
		ShowBasic();
		CalCostMat(m_curLevel);
		ShowMats();
		UpdateBar();
		ShowProp();
	}

	private void ShowMats()
	{
		m_itemPool.Deactive();
		foreach (ItemInfo confItem in m_confItems)
		{
			bool p = false;
			DestinyOneGradeMatItemUIController destinyOneGradeMatItemUIController = m_itemPool.Allocate(out p);
			if (p)
			{
				destinyOneGradeMatItemUIController.EventOnItemClick += OnItemClick;
			}
			int p2 = (int)BagUtilty.GetItemNum(confItem.ItemId, confItem.ItemType);
			if (confItem.ItemId == 405000033)
			{
				p2 = m_actor._0024NLd();
			}
			destinyOneGradeMatItemUIController.ShowView(confItem, p2);
		}
		RefreshOneKeyCompleteView();
	}

	private void RefreshOneKeyCompleteView()
	{
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId3);
		if ((bool)m_oneKeyCompletionView)
		{
			m_oneKeyCompletionView.Refresh(m_confItems, p);
		}
	}

	private void CalCostMat(int p1)
	{
		m_confItems.Clear();
		ImmediateGradeUtils.CalculateDestinyMat(m_actor, m_stepInfo, p1, m_confItems);
		m_confItems = BagItemHelper._0024XmB(m_confItems);
	}

	private void ShowBasic()
	{
		bool flag = string.IsNullOrEmpty(m_confStepInfo.Icon);
		if (!string.IsNullOrEmpty(m_confStepInfo.Icon))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(m_confStepInfo.Icon);
			m_image.sprite = AssetUtility.GetSprite(m_confStepInfo.Icon);
		}
		m_curLevelText.text = m_stepInfo.Level.ToString();
		m_numText.text = m_stepInfo.Level.ToString();
		m_nameText.text = m_confStepInfo.Name;
		m_group.SetActiveSafely(p2: false);
		m_sideIcon.SetActiveSafely(p2: false);
		m_defaultIcon.SetActiveSafely(flag);
		m_amountGroup.SetActiveSafely(p2: true);
		if (!flag)
		{
			if (m_confStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
			{
				m_group.SetActiveSafely(p2: true);
			}
			else
			{
				m_sideIcon.SetActiveSafely(p2: true);
			}
		}
	}

	private void ShowProp()
	{
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = m_actor._0024VLd(m_stepInfo.StepId, m_minLevel);
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = m_actor._0024VLd(m_stepInfo.StepId, m_curLevel);
		m_propItemCtrlLst.ForEach((DestinyOneGradePropItemUIController p2) =>
		{
			p2.SetActiveSafely(p2: false);
		});
		if (configDataCharacterStargazingLevelInfo2 == null)
		{
			Debug.LogWarning("In ShowProp,nextLevelCfg is null ~~~~");
		}
		else if (configDataCharacterStargazingLevelInfo2.Properties.Count > 0)
		{
			string[] array = ConfigDataUtils._0024Shb(configDataCharacterStargazingLevelInfo2.Descript2StrKey).Split('/');
			for (int num = 0; num < configDataCharacterStargazingLevelInfo2.Properties.Count; num++)
			{
				CommonPropertyInfo commonPropertyInfo = configDataCharacterStargazingLevelInfo2.Properties.get_Item(num);
				int p = 0;
				if (configDataCharacterStargazingLevelInfo != null && configDataCharacterStargazingLevelInfo.Properties.Count > num)
				{
					p = configDataCharacterStargazingLevelInfo.Properties.get_Item(num).Value;
				}
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
				m_propItemCtrlLst.get_Item(num).ShowProperty(configDataPropertiesInfo, p, commonPropertyInfo.Value, (configDataCharacterStargazingLevelInfo != null) ? array[num] : null, array[num]);
			}
		}
		else
		{
			m_propItemCtrlLst.get_Item(0).ShowProperty(null, 0, 0, (configDataCharacterStargazingLevelInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterStargazingLevelInfo.Descript2StrKey) : null, ConfigDataUtils._0024Shb(configDataCharacterStargazingLevelInfo2.Descript2StrKey));
		}
	}

	private void OnItemClick(ItemInfo p1, int p2)
	{
		if (OnItemPath != null)
		{
			OnItemPath(p1.ItemType, p1.ItemId, p1.Count);
		}
	}

	private void OnSliderEndDrag(GameObject p1, PointerEventData p2)
	{
		UpdateBar();
	}

	private void UpdateBar()
	{
		float value = ((m_maxLevel - m_minLevel > 0) ? ((float)(m_curLevel - m_minLevel) / (float)(m_maxLevel - m_minLevel)) : 1f);
		m_slider.value = value;
		UpdateBarIntent();
	}

	private void UpdateBarIntent()
	{
		string format = "{0}<size=33>/{1}</size>";
		m_levelText.text = string.Format(format, m_curLevel, m_maxLevel);
		bool flag = m_curLevel > m_minLevel;
		m_confirmButton.GetComponent<CommonUIStateController>();
		m_confirmButton.SetActiveSafely(flag);
		bool flag2 = GameStaticVar.gamePlayer._0024hOD(m_actor._0024IJC(), m_stepInfo.StepId, m_curLevel, out var _);
		if (flag)
		{
			if (flag2)
			{
				UIUtility.SetImageDefault(m_confirmButton.gameObject);
			}
			else
			{
				UIUtility.SetImageGray(m_confirmButton.gameObject);
			}
		}
	}

	private void OnMinusClick()
	{
		if (m_curLevel > m_minLevel)
		{
			m_curLevel--;
			ShowInternal();
		}
	}

	private void OnAddClick()
	{
		if (m_curLevel < m_maxLevel)
		{
			m_curLevel++;
			ShowInternal();
		}
	}

	private void OnProgressCb(float p1)
	{
		int num = m_minLevel + Mathf.RoundToInt(p1 * (float)(m_maxLevel - m_minLevel));
		if (num != m_curLevel)
		{
			m_curLevel = num;
			CalCostMat(m_curLevel);
			ShowProp();
			ShowMats();
			UpdateBarIntent();
		}
	}
}
