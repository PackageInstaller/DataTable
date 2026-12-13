using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactOneUpgradeUIController : UIControllerBase
{
	private int m_charId;

	private Dictionary<PropertiesId, Turple<PropertiesId, int, int>> m_props = new Dictionary<PropertiesId, Turple<PropertiesId, int, int>>();

	private GameObjectPool<WeaponManualPropUIController> m_propItemPool = new GameObjectPool<WeaponManualPropUIController>();

	private GameObjectPool<WeaponItemBtnUIController> m_materialItemPool = new GameObjectPool<WeaponItemBtnUIController>();

	private WeaponItemBtnUIController m_qirenMat;

	public Action<List<UTuple<int, int>>> ActionOnBatchExchangeMaterial;

	private int m_autoExchangeCommonItemId;

	private List<BlackJack.UtilityTools.Tuple<ItemInfo, int, int>> m_batchExchangeMaterials = new List<BlackJack.UtilityTools.Tuple<ItemInfo, int, int>>();

	private ItemInfo m_needCommonItemInfo = new ItemInfo();

	private const string StrRed = "<color=#F31B19FF>{0}</color>/{1}";

	private const string StrGreen = "<color=#23ED7DFF>{0}</color>/{1}";

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotCenter;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter/SlotCenter/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerIconImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter/SlotCenter/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerIconGrayImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_smallIconImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_smallIconText;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/ButtonL", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonLeft;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/ButtonR", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonRight;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig/Slot1/LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bigLockImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig/Slot1/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bigImage2;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotSmall;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotSmallCtrl;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBig;

	[AutoBind("./Detail/RsualtGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rsualtGroupNew;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_quenchGroup;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qirenMatTran;

	[AutoBind("./Detail/RsualtGroupNew/Text_Locked", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text_Locked;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lvGroup;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/RsualtGroupNew/DoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_doneGroup;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton1;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText1;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText2;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText3;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/CompleteGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeGroup;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/CompleteGroup/CompleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_completeBtn;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/CompleteGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_completeItemBtn;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/CompleteGroup/ItemButton1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_completeItemImg;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/CompleteGroup/ItemButton1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeItemCount;

	[AutoBind("./Detail/RsualtGroupNew/TitlePatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_titlePatternImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public StaticActor StaticActor { get; set; }

	public bool IsLock => !StaticActor._0024tGd(DivineWeaponEnhanceUnitInfo);

	public CharacterDivineWeaponEnhanceUnitInfo DivineWeaponEnhanceUnitInfo => StaticActor._0024rGd(UnitInfoConf.ID);

	public ConfigDataDivineWeaponEnhanceUnitInfo UnitInfoConf { get; protected set; }

	public int TargetLevel { get; private set; }

	public event Action<ItemType, int, int> EventWeaponShowMat;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_hp.SetActiveSafely(_1: false);
		m_itemButton1.SetActiveSafely(_1: false);
		m_propItemPool.Setup(m_hp, m_content);
		m_materialItemPool.Setup(m_itemButton1.gameObject, m_quenchGroup.gameObject);
		m_buttonLeft.onClick.AddListener(OnLeftButtonClick);
		m_buttonRight.onClick.AddListener(OnRightButtonClick);
		m_qirenMat = GameObjectUtility.AddControllerToGameObject<WeaponItemBtnUIController>(m_qirenMatTran);
		m_qirenMat.EventOnItemClick += OnMatClick;
		m_completeBtn.AddClickListener(OnCompleteBtnClick);
		m_completeItemBtn.AddClickListener(OnCompleteItemBtnClick);
	}

	public void SetPropLevelUpAni(Action _1)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_slotSmallCtrl.SetToUIStateExtra("Light", _1: false, _1: true, delegate
		{
			LockUITask.HideLockUI();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, bool _1)
	{
		StaticActor = _1;
		m_charId = _1._0024QeC();
		UnitInfoConf = _1;
		if (_1)
		{
			TargetLevel = _1.UnitLevelInfos.Count;
		}
		if (TargetLevel > _1.UnitLevelInfos.Count)
		{
			Debug.LogError("divineweapon oneupgrade level error");
		}
		ShowInternal(_1);
	}

	private void ShowInternal(ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		StaticActor._0024qjd()._0024RGd();
		int num = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
		if (levelConf == null)
		{
			Debug.LogError("in ShowInternal, levelConf error!，UnitId is " + _1.ID + "   level is " + num);
			return;
		}
		m_nameText.text = ConfigDataUtils._0024kGb(levelConf.NameStrKey);
		m_scrollRect.normalizedPosition = Vector2.one;
		m_slotSmall.SetActiveSafely(_1: false);
		m_slotCenter.SetActiveSafely(_1: false);
		m_slotBig.SetActiveSafely(_1: false);
		m_slotCenter.SetActiveSafely(_1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit);
		if (_1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			m_slotSmall.SetActiveSafely(_1: true);
			m_smallIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_smallIconText.text = TargetLevel + "/" + DivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count;
			CommonUIStateController component = m_slotSmall.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((DivineWeaponEnhanceUnitInfo.Level > 0) ? "Normal" : "Gray");
			}
		}
		else if (_1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
		{
			m_slotBig.SetActiveSafely(_1: true);
			m_bigImage2.sprite = AssetUtility.GetSprite(levelConf.Icon);
			CommonUIStateController component2 = m_slotBig.GetComponent<CommonUIStateController>();
			if ((bool)component2)
			{
				if (DivineWeaponEnhanceUnitInfo.Level > 0)
				{
					component2.SetToUIStateExtra("Normal");
				}
				else
				{
					component2.SetToUIStateExtra(IsLock ? "Lock" : "CanOpen");
				}
			}
		}
		else
		{
			m_slotCenter.SetActiveSafely(_1: true);
			m_centerIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_centerIconGrayImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			CommonUIStateController component3 = m_slotCenter.GetComponent<CommonUIStateController>();
			if ((bool)component3)
			{
				component3.SetToUIStateExtra((StaticActor._0024FJC() == 0) ? "Gray" : "Normal");
			}
		}
		m_quenchGroup.SetActiveSafely(_1: false);
		m_buttonGroup.SetActiveSafely(_1: false);
		m_lvGroup.SetActiveSafely(_1: false);
		m_doneGroup.SetActiveSafely(_1: false);
		m_titlePatternImage.SetActiveSafely(_1: false);
		ShowProp(_1);
		ShowMat();
	}

	private void ShowMat()
	{
		m_quenchGroup.SetActiveSafely(_1: true);
		m_buttonGroup.SetActiveSafely(_1: true);
		m_titlePatternImage.SetActiveSafely(_1: true);
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		DivineWeaponEnhanceGroupType  = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int _2 = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(StaticActor, UnitInfoConf, ref , ref _2);
		List<ItemInfo> list = gamePlayer._0024EHD(m_charId, , _2, TargetLevel);
		list.Sort((ItemInfo itemInfo3, ItemInfo itemInfo4) => itemInfo3.ItemId - itemInfo4.ItemId);
		ItemInfo itemInfo = null;
		bool flag = false;
		int num = 0;
		m_batchExchangeMaterials.Clear();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2).ItemId == 402022001)
			{
				itemInfo = list.get_Item(num2);
				flag = true;
				continue;
			}
			WeaponItemBtnUIController weaponItemBtnUIController = m_materialItemPool.Refresh(num2 + (flag ? (-1) : 0), out var _3);
			if (_3)
			{
				weaponItemBtnUIController.EventOnItemClick += OnMatClick;
			}
			weaponItemBtnUIController.ShowView(list.get_Item(num2), m_charId);
			ItemInfo itemInfo2 = list.get_Item(num2);
			int num3 = GameStaticVar.gamePlayer._0024nOd(itemInfo2.ItemType, itemInfo2.ItemId);
			if (num3 < itemInfo2.Count)
			{
				ItemInfo neededCommonExchangeMaterialCount = GetNeededCommonExchangeMaterialCount(itemInfo2, out var _4);
				if (neededCommonExchangeMaterialCount != null)
				{
					m_needCommonItemInfo = neededCommonExchangeMaterialCount;
					num += neededCommonExchangeMaterialCount.Count;
					m_batchExchangeMaterials.Add(new BlackJack.UtilityTools.Tuple<ItemInfo, int, int>(neededCommonExchangeMaterialCount, _4, itemInfo2.Count - num3));
				}
			}
		}
		UpdateCompleteInfo(m_needCommonItemInfo.ItemId, num);
		m_qirenMatTran.SetActiveSafely(flag);
		if (flag)
		{
			m_qirenMat.ShowView(itemInfo, m_charId);
		}
		m_materialItemPool.DeactiveFrom(list.Count + (flag ? (-1) : 0));
		int _5 = 0;
		bool flag2 = GameStaticVar.gamePlayer._0024DHD(m_charId, , _2, TargetLevel, out _5);
		CommonUIStateController component = m_confirmButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		}
	}

	private void ShowProp(ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		m_propItemPool.Deactive();
		m_descText1.SetActiveSafely(_1: false);
		m_descText2.SetActiveSafely(_1: false);
		if (_1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer == null)
			{
				return;
			}
			DivineWeaponEnhanceGroupType _2 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
			int _3 = 0;
			ArtifactUtils.GetEnhanceGroupTypAndIndex(StaticActor, UnitInfoConf, ref _2, ref _3);
			m_props.Clear();
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(DivineWeaponEnhanceUnitInfo.Level);
			foreach (CommonPropertyInfo property in DivineWeaponEnhanceUnitInfo.GetLevelConf(TargetLevel).Properties)
			{
				if (!m_props.ContainsKey(property.Id))
				{
					m_props.set_Item(property.Id, new Turple<PropertiesId, int, int>(property.Id, 0, 0));
				}
				Turple<PropertiesId, int, int> turple = m_props.get_Item(property.Id);
				turple.Elem3 += property.Value;
				if (levelConf == null)
				{
					continue;
				}
				foreach (CommonPropertyInfo property2 in levelConf.Properties)
				{
					if (property2.Id == property.Id)
					{
						turple.Elem2 = property2.Value;
						break;
					}
				}
			}
			{
				foreach (Turple<PropertiesId, int, int> value in m_props.Values)
				{
					m_propItemPool.Allocate(out var _).ShowProp(_1: true, value.Elem1, value.Elem3, value.Elem2, value.Elem3 != 0);
				}
				return;
			}
		}
		if (_1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
		{
			int num = (IsLock ? 1 : StaticActor._0024FJC());
			num = ((num <= 0) ? 1 : num);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf2 = DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
			m_descText1.SetActiveSafely(_1: true);
			m_descText1.text = ConfigDataUtils._0024kGb(levelConf2.DescStrKey);
		}
		else
		{
			int num2 = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf3 = DivineWeaponEnhanceUnitInfo.GetLevelConf(num2);
			m_descText1.SetActiveSafely(_1: true);
			m_descText1.text = ConfigDataUtils._0024kGb(levelConf3.DescStrKey);
		}
	}

	private void UpdateCompleteInfo(int _1, int _1)
	{
		m_completeGroup.SetActiveSafely(_1 > 0);
		if (_1 > 0 && _1 > 0)
		{
			int num = GameStaticVar.gamePlayer._0024MOd(_1, ItemType.ItemType_Material);
			UIUtility.SetItemIcon(m_completeItemImg, _1);
			string text = ((num >= _1) ? $"<color=#23ED7DFF>{_1}</color>/{num}" : $"<color=#F31B19FF>{_1}</color>/{num}");
			m_completeItemCount.SetTextSafely(text);
		}
	}

	private void OnCompleteBtnClick()
	{
		if (m_batchExchangeMaterials.Count <= 0)
		{
			return;
		}
		if (m_batchExchangeMaterials.Sum((BlackJack.UtilityTools.Tuple<ItemInfo, int, int> tuple) => tuple.Item1.Count) > GameStaticVar.gamePlayer._0024MOd(m_batchExchangeMaterials.get_Item(0).Item1.ItemId, m_batchExchangeMaterials.get_Item(0).Item1.ItemType))
		{
			TipWindowUITask.ShowTipWindow(5603, TipWindowUITask.TipType.Normal);
		}
		else if (ActionOnBatchExchangeMaterial != null)
		{
			ActionOnBatchExchangeMaterial(m_batchExchangeMaterials.Select((BlackJack.UtilityTools.Tuple<ItemInfo, int, int> tuple) => new UTuple<int, int>(tuple.Item2, tuple.Item3)).ToList());
		}
	}

	private void OnCompleteItemBtnClick()
	{
		if (m_needCommonItemInfo != null)
		{
			CommonUITask.Instance.ShowItemDescView(m_needCommonItemInfo.ItemType, m_needCommonItemInfo.ItemId, m_completeItemBtn.gameObject);
		}
	}

	private void OnMatClick(ItemInfo _1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(_1.ItemType, _1.ItemId, _1.Count);
		}
	}

	private void OnLeftButtonClick()
	{
		if (TargetLevel > DivineWeaponEnhanceUnitInfo.Level + 1)
		{
			int targetLevel = TargetLevel - 1;
			TargetLevel = targetLevel;
			ShowInternal(UnitInfoConf);
		}
	}

	private void OnRightButtonClick()
	{
		if (TargetLevel < UnitInfoConf.UnitLevelInfos.Count)
		{
			int targetLevel = TargetLevel + 1;
			TargetLevel = targetLevel;
			ShowInternal(UnitInfoConf);
		}
	}

	private ItemInfo GetNeededCommonExchangeMaterialCount(ItemInfo _1, out int _1)
	{
		_1 = 0;
		List<GetPathData> itemPathDataList = UIUtility.GetItemPathDataList(_1.ItemId, _1.ItemType);
		if (itemPathDataList == null)
		{
			return null;
		}
		foreach (GetPathData item in itemPathDataList)
		{
			if (item.PathType != GetPathType.GetPathType_CommonMaterial || !ItemApproachExtension.IsApproachShow(item))
			{
				continue;
			}
			int num = _1.Count - GameStaticVar.gamePlayer._0024nOd(_1.ItemType, _1.ItemId);
			if (num > 0)
			{
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(item.ID);
				if (configDataExchangeStoreItemInfo != null && configDataExchangeStoreItemInfo.NeedItems.Count != 0)
				{
					ItemInfo itemInfo = configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Copy();
					_1 = item.ID;
					itemInfo.Count = num * configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count;
					return itemInfo;
				}
			}
		}
		return null;
	}
}
