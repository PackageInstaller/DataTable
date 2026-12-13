using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class OneGradePanelUIController : UIControllerBase
{
	public GameObjectPool<OneGradePanelMatItemUIController> m_itemPool = new GameObjectPool<OneGradePanelMatItemUIController>();

	public List<ItemInfo> m_confItems = new List<ItemInfo>();

	public StaticActor m_actor;

	public OneGradePanelUITask.CharOneGradePanelType m_panelType;

	public CharacterEquipInfo m_equipInfo;

	public List<CharacterEquipType> m_equipLst = new List<CharacterEquipType>();

	public CharacterEquipType m_characterEquipType;

	private CharacterEquipmentItemUIController m_equipIemCtrl;

	public int m_minLevel;

	public int m_curLevel;

	public int m_maxLevel;

	public List<PropertyShow> m_curProp = new List<PropertyShow>();

	public List<PropertyShow> m_chgProp = new List<PropertyShow>();

	public PropertiesCalculaterNoCache m_propertiesCalculater = new PropertiesCalculaterNoCache();

	public CharacterWeaponEnhancePropertiesProvider m_enhanceProvider = new CharacterWeaponEnhancePropertiesProvider();

	public CharacterWeaponGradePropertiesProvider m_gradeProvider = new CharacterWeaponGradePropertiesProvider();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detail;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ConfirmButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_confirmText;

	[AutoBind("./Detail/ConfirmButton/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_confirmText2;

	[AutoBind("./Detail/CostListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/CostListScrollView/Viewport/Content/CostGroup0", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costGroup0;

	[AutoBind("./Detail/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneKeyCompletionGameObject;

	public OneKeyCompletionView m_oneKeyCompletionView;

	[AutoBind("./Detail/UpGroup/Right", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_right;

	[AutoBind("./Detail/UpGroup/Left", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_left;

	[AutoBind("./Detail/UpGroup/JewelryDummy/Image/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_equipIconImage;

	[AutoBind("./Detail/UpGroup/WeaponDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponDummy;

	[AutoBind("./Detail/UpGroup/JewelryDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jewelryDummy;

	[AutoBind("./Detail/UpGroup/CuiHuoNameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cuiHuoNameGroup;

	[AutoBind("./Detail/UpGroup/CuiHuoNameGroup/MiddleDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_middleDi;

	[AutoBind("./Detail/UpGroup/CuiHuoNameGroup/LongDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_longDi;

	[AutoBind("./Detail/UpGroup/CuiHuoNameGroup/WeaponNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponNameText;

	[AutoBind("./Detail/UpGroup/JingHuaNameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jingHuanameText;

	[AutoBind("./Detail/UpGroup/PropertyGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/UpGroup/PropertyGroup/Prop0", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prop0;

	[AutoBind("./Detail/UpGroup/PropertyGroup/Prop1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prop1;

	[AutoBind("./Detail/UpGroup/PropertyGroup/Prop2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prop2;

	[AutoBind("./Detail/UpGroup/PropertyGroup/Prop3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prop3;

	[AutoBind("./Detail/UpGroup/PropertyGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusButton;

	[AutoBind("./Detail/UpGroup/PropertyGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Detail/UpGroup/PropertyGroup/SlideGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./Detail/UpGroup/TitleGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleWeaponText;

	[AutoBind("./Detail/UpGroup/TitleGroup/LevelText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleEquipText;

	private WeaponInfo WeaponInfo => m_actor._0024fid();

	private ConfigDataWeaponGradeInfo GradeInfo => m_actor._0024WDC();

	public event Action<ItemType, int, int> OnItemPath;

	public event Action<CharacterEquipType> OnEquipChg;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, OneGradePanelUITask.CharOneGradePanelType _1, CharacterEquipType _1)
	{
		m_actor = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		m_panelType = _1;
		m_characterEquipType = _1;
		m_equipInfo = m_actor._0024bhd(_1);
		UpdateLevel();
		ShowInternal();
	}

	private void UpdateLevel()
	{
		if (m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon)
		{
			m_maxLevel = m_actor._0024zfC();
			m_curLevel = ((m_curLevel == 0) ? GetWeaponMaxLevel() : m_curLevel);
			m_curLevel = ((m_curLevel < ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv) ? m_curLevel : ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv);
			m_minLevel = WeaponInfo.EnhanceLevel;
		}
		else
		{
			m_maxLevel = CharacterUtil.GetActorMaxSection(m_actor, m_equipInfo.EquipType);
			m_curLevel = ((m_curLevel == 0) ? GetCanEquipMaxLevel() : m_curLevel);
			m_curLevel = ((m_curLevel < m_maxLevel) ? m_curLevel : m_maxLevel);
			m_minLevel = m_equipInfo.Section;
		}
	}

	public void CleanCache()
	{
		m_minLevel = 0;
		m_maxLevel = 0;
		m_curLevel = 0;
		m_curProp.Clear();
		m_chgProp.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_costGroup0.gameObject, m_content);
		m_costGroup0.SetActiveSafely(_1: false);
		m_minusButton.onClick.AddListener(OnMinusClick);
		m_addButton.onClick.AddListener(OnAddClick);
		m_propertiesCalculater._0024mw(m_enhanceProvider);
		m_propertiesCalculater._0024mw(m_gradeProvider);
		m_enhanceProvider._0024Ibb(1);
		m_right.onClick.AddListener(OnRightCb);
		m_left.onClick.AddListener(OnLeftCb);
		m_slider.onValueChanged.AddListener(OnProgressCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_jewelryDummy.transform, worldPositionStays: false);
		m_equipIemCtrl = gameObject.GetComponent<CharacterEquipmentItemUIController>();
		if (m_equipIemCtrl == null)
		{
			m_equipIemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		}
		m_equipLst = new List<CharacterEquipType>
		{
			CharacterEquipType.CharacterEquipType_Cuirass,
			CharacterEquipType.CharacterEquipType_Helmet,
			CharacterEquipType.CharacterEquipType_Hangings,
			CharacterEquipType.CharacterEquipType_Utensil
		};
		EventTriggerDragListener eventTriggerDragListener = m_slider.gameObject.AddComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener != null)
		{
			eventTriggerDragListener.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(eventTriggerDragListener.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnSliderEndDrag));
		}
		m_oneKeyCompletionView = GameObjectUtility.AddControllerToGameObject<OneKeyCompletionView>(m_oneKeyCompletionGameObject);
	}

	public void ShowInternal()
	{
		ShowBasic();
		ShowMats();
		UpdateBar();
		ShowProp();
	}

	private void ShowBasic()
	{
		m_detail.SetToUIStateExtra((m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon) ? "Weapon" : "Jewelry");
		m_confirmText.SetActiveSafely(m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon);
		m_confirmText2.SetActiveSafely(m_panelType != OneGradePanelUITask.CharOneGradePanelType.Weapon);
		m_titleWeaponText.SetActiveSafely(m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon);
		m_titleEquipText.SetActiveSafely(m_panelType != OneGradePanelUITask.CharOneGradePanelType.Weapon);
		if (m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon)
		{
			m_weaponNameText.text = ConfigDataUtils._0024kGb(GradeInfo.NameStrKey);
			m_weaponDummy.sprite = AssetUtility.GetSprite(GradeInfo.Image);
			m_middleDi.SetActiveSafely(ConfigDataUtils._0024kGb(GradeInfo.NameStrKey).Length <= 3);
			m_longDi.SetActiveSafely(ConfigDataUtils._0024kGb(GradeInfo.NameStrKey).Length > 3);
			return;
		}
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(m_equipInfo);
		m_jingHuanameText.text = ConfigDataUtils._0024kGb(confEquipRarityInfo.NameStrKey);
		int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_equipInfo);
		m_equipInfo._0024ogb(out var );
		m_equipIemCtrl.ShowInfo(confEquipRarityInfo, , curSectionByRaraty);
		m_equipIemCtrl.ShowStarGroup(_1: false);
		m_equipIemCtrl.transform.SetAsFirstSibling();
		if (m_equipIconImage != null)
		{
			m_equipIconImage.sprite = AssetUtility.GetSprite(CharacterUIUtility.GetEquipTypeImg(m_equipInfo.EquipType));
		}
	}

	private void UpdateBar()
	{
		float value = (float)(m_curLevel - m_minLevel) / (float)(m_maxLevel - m_minLevel);
		m_slider.value = value;
		UpdateBarIntent();
	}

	private void UpdateBarIntent()
	{
		string format = "{0}<size=33>/{1}</size>";
		m_levelText.text = string.Format(format, m_curLevel, m_maxLevel);
		if (m_panelType == OneGradePanelUITask.CharOneGradePanelType.Equip)
		{
			int num = m_curLevel - 1;
			int num2 = m_maxLevel - 1;
			format = "+{0}<size=33>/+{1}</size>";
			m_levelText.text = string.Format(format, num, num2);
		}
		bool flag = m_curLevel > m_minLevel;
		m_confirmButton.GetComponent<CommonUIStateController>();
		m_confirmButton.SetActiveSafely(flag);
		bool flag2 = GameStaticVar.gamePlayer._0024ucD(m_confItems);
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

	private void OnSliderEndDrag(GameObject _1, PointerEventData _1)
	{
		UpdateBar();
	}

	private void ShowMats()
	{
		m_itemPool.Deactive();
		CalCostMat(m_curLevel);
		foreach (ItemInfo confItem in m_confItems)
		{
			bool  = false;
			OneGradePanelMatItemUIController oneGradePanelMatItemUIController = m_itemPool.Allocate(out );
			if ()
			{
				oneGradePanelMatItemUIController.EventOnItemClick += OnItemClick;
			}
			oneGradePanelMatItemUIController.ShowView(confItem);
		}
		RefreshOneKeyCompleteView();
	}

	private void RefreshOneKeyCompleteView()
	{
		int num = 0;
		switch (m_panelType)
		{
		case OneGradePanelUITask.CharOneGradePanelType.Weapon:
			num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId2);
			break;
		case OneGradePanelUITask.CharOneGradePanelType.Equip:
			num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_OneKeyCompletionItemId1);
			break;
		}
		if ((bool)m_oneKeyCompletionView)
		{
			m_oneKeyCompletionView.Refresh(m_confItems, num);
		}
	}

	private void OnItemClick(ItemInfo _1, int _1)
	{
		if (OnItemPath != null)
		{
			OnItemPath(_1.ItemType, _1.ItemId, _1.Count);
		}
	}

	private void CalCostMat(int _1)
	{
		m_confItems.Clear();
		if (m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon)
		{
			for (int i = m_actor._0024vDC(); i < _1; i++)
			{
				foreach (ItemInfo item2 in m_actor._0024gid(i))
				{
					AddItem(item2);
				}
			}
			ItemInfo itemInfo = m_confItems.Find((ItemInfo itemInfo3) => itemInfo3.ItemType == ItemType.ItemType_Currency && itemInfo3.ItemId == 1);
			if (itemInfo != null)
			{
				ItemInfo item = itemInfo.Clone();
				m_confItems.Remove(itemInfo);
				m_confItems.Insert(0, item);
			}
			return;
		}
		int section = m_equipInfo.Section;
		int num = 0;
		for (int num2 = section; num2 < _1; num2++)
		{
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = CharacterUtil.GetConfEquipEnhanceInfoByIdAndType(m_actor._0024QeC(), m_equipInfo.EquipType, num2);
			foreach (ItemInfo needItem in confEquipEnhanceInfoByIdAndType.NeedItems)
			{
				AddItem(needItem);
			}
			num += confEquipEnhanceInfoByIdAndType.MoneyCost;
		}
		if (num > 0)
		{
			ItemInfo itemInfo2 = new ItemInfo();
			itemInfo2.Count = num;
			itemInfo2.ItemId = 1;
			itemInfo2.ItemType = ItemType.ItemType_Currency;
			m_confItems.Insert(0, itemInfo2);
		}
	}

	private void AddItem(ItemInfo _1)
	{
		ItemInfo itemInfo = m_confItems.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == _1.ItemId);
		if (itemInfo != null)
		{
			itemInfo.Count += _1.Count;
		}
		else
		{
			m_confItems.Add(_1.Clone());
		}
	}

	private void ShowProp()
	{
		CalProp();
		SetSingleProp(m_prop0, (m_curProp.Count > 0) ? m_curProp.get_Item(0) : null);
		SetSingleProp(m_prop1, (m_curProp.Count > 1) ? m_curProp.get_Item(1) : null);
		SetSingleProp(m_prop2, (m_chgProp.Count > 0) ? m_chgProp.get_Item(0) : null);
		SetSingleProp(m_prop3, (m_chgProp.Count > 1) ? m_chgProp.get_Item(1) : null);
	}

	private void CalProp()
	{
		m_curProp.Clear();
		m_chgProp.Clear();
		if (m_panelType == OneGradePanelUITask.CharOneGradePanelType.Weapon)
		{
			CharacterUtil.GetCharWeaponShowProp(m_curProp, m_actor);
			m_enhanceProvider._0024jbb(m_curLevel);
			m_gradeProvider._0024Hbb(GradeInfo);
			PropertyShow propValue = GetPropValue(PropertiesId.PropertiesId_HpMaxWeapon_F);
			if (propValue != null)
			{
				m_chgProp.Add(propValue);
			}
			PropertyShow propValue2 = GetPropValue(PropertiesId.PropertiesId_PhysicDefendWeapon_F);
			if (propValue2 != null)
			{
				m_chgProp.Add(propValue2);
			}
			PropertyShow propValue3 = GetPropValue(PropertiesId.PropertiesId_MagicDefendWeapon_F);
			if (propValue3 != null)
			{
				m_chgProp.Add(propValue3);
			}
			PropertyShow propValue4 = GetPropValue(PropertiesId.PropertiesId_AttackWeapon_F);
			if (propValue4 != null)
			{
				m_chgProp.Add(propValue4);
			}
			PropertyShow propValue5 = GetPropValue(PropertiesId.PropertiesId_SpiritWeapon_F);
			if (propValue5 != null)
			{
				m_chgProp.Add(propValue5);
			}
			return;
		}
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_equipInfo);
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = CharacterUtil.GetConfEquipEnhanceInfoByIdAndType(m_equipInfo.CharId, m_equipInfo.EquipType, m_curLevel);
		foreach (CommonPropertyInfo property in confEquipEnhanceInfo.Properties)
		{
			m_curProp.Add(GetEquipProp(property));
		}
		if (confEquipEnhanceInfoByIdAndType == null)
		{
			return;
		}
		foreach (CommonPropertyInfo property2 in confEquipEnhanceInfoByIdAndType.Properties)
		{
			m_chgProp.Add(GetEquipProp(property2));
		}
	}

	private PropertyShow GetEquipProp(CommonPropertyInfo _1)
	{
		return new PropertyShow
		{
			m_propertyId = _1.Id,
			m_propertyValue = (Fix64)_1.Value,
			m_propertyValyeMax = Fix64.Zero
		};
	}

	private PropertyShow GetPropValue(PropertiesId _1)
	{
		Fix64 fix = m_propertiesCalculater._0024ubC(_1);
		if (fix > Fix64.Zero)
		{
			return new PropertyShow
			{
				m_propertyId = _1,
				m_propertyValue = fix,
				m_propertyValyeMax = Fix64.Zero
			};
		}
		return null;
	}

	private void SetSingleProp(GameObject _1, PropertyShow _1)
	{
		if (_1 == null || _1 == null)
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		_1.SetActiveSafely(_1: true);
		Image image = UIUtility.FindChildComponent<Image>(_1, "IconImage");
		Text text = UIUtility.FindChildComponent<Text>(_1, "AddValueText");
		Text text2 = UIUtility.FindChildComponent<Text>(_1, "TitleText");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.m_propertyId);
		text2.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)_1.m_propertyId, (int)(long)_1.m_propertyValue);
		text.text = propertyValueById;
		UIUtility.SetCharacterPropImg(image, _1.m_propertyId);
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

	private void OnProgressCb(float _1)
	{
		int num = m_minLevel + Mathf.RoundToInt(_1 * (float)(m_maxLevel - m_minLevel));
		if (num != m_curLevel)
		{
			m_curLevel = num;
			ShowProp();
			ShowMats();
			UpdateBarIntent();
		}
	}

	private void OnRightCb()
	{
		for (int i = m_equipLst.IndexOf(m_characterEquipType) + 1; i < m_equipLst.Count; i++)
		{
			CharacterEquipType characterEquipType = m_equipLst.get_Item(i);
			int section = m_actor._0024bhd(m_equipLst.get_Item(i)).Section;
			int actorMaxSection = CharacterUtil.GetActorMaxSection(m_actor, characterEquipType);
			if (section < actorMaxSection)
			{
				m_characterEquipType = characterEquipType;
				break;
			}
		}
		m_equipInfo = m_actor._0024bhd(m_characterEquipType);
		UpdateLevel();
		m_curLevel = GetCanEquipMaxLevel();
		ShowInternal();
		if (OnEquipChg != null)
		{
			OnEquipChg(m_characterEquipType);
		}
	}

	private void OnLeftCb()
	{
		for (int num = m_equipLst.IndexOf(m_characterEquipType) - 1; num >= 0; num--)
		{
			CharacterEquipType characterEquipType = m_equipLst.get_Item(num);
			int section = m_actor._0024bhd(m_equipLst.get_Item(num)).Section;
			int actorMaxSection = CharacterUtil.GetActorMaxSection(m_actor, characterEquipType);
			if (section < actorMaxSection)
			{
				m_characterEquipType = characterEquipType;
				break;
			}
		}
		m_equipInfo = m_actor._0024bhd(m_characterEquipType);
		UpdateLevel();
		m_curLevel = GetCanEquipMaxLevel();
		ShowInternal();
		if (OnEquipChg != null)
		{
			OnEquipChg(m_characterEquipType);
		}
	}

	private int GetCanEquipMaxLevel()
	{
		int result = m_equipInfo.Section;
		int section = m_equipInfo.Section;
		int actorMaxSection = CharacterUtil.GetActorMaxSection(m_actor, m_equipInfo.EquipType);
		for (int i = section + 1; i <= actorMaxSection && CharacterUtil.CanEquipEnhanceTarget(m_actor._0024QeC(), m_equipInfo.EquipType, i); i++)
		{
			result = i;
		}
		return result;
	}

	private int GetWeaponMaxLevel()
	{
		int  = 0;
		int i;
		for (i = WeaponInfo.EnhanceLevel + 1; i <= m_maxLevel && GameStaticVar.gamePlayer._0024riD(m_actor._0024QeC(), i, out ); i++)
		{
		}
		return i - 1;
	}
}
