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

	public bool IsLock => !StaticActor._0024Xmd(DivineWeaponEnhanceUnitInfo);

	public CharacterDivineWeaponEnhanceUnitInfo DivineWeaponEnhanceUnitInfo => StaticActor._0024Vmd(UnitInfoConf.ID);

	public ConfigDataDivineWeaponEnhanceUnitInfo UnitInfoConf { get; protected set; }

	public int TargetLevel { get; private set; }

	public event Action<ItemType, int, int> EventWeaponShowMat;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_hp.SetActiveSafely(p2: false);
		m_itemButton1.SetActiveSafely(p2: false);
		m_propItemPool.Setup(m_hp, m_content);
		m_materialItemPool.Setup(m_itemButton1.gameObject, m_quenchGroup.gameObject);
		m_buttonLeft.onClick.AddListener(OnLeftButtonClick);
		m_buttonRight.onClick.AddListener(OnRightButtonClick);
		m_qirenMat = GameObjectUtility.AddControllerToGameObject<WeaponItemBtnUIController>(m_qirenMatTran);
		m_qirenMat.EventOnItemClick += OnMatClick;
		m_completeBtn.AddClickListener(OnCompleteBtnClick);
		m_completeItemBtn.AddClickListener(OnCompleteItemBtnClick);
	}

	public void SetPropLevelUpAni(Action p1)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_slotSmallCtrl.SetToUIStateExtra("Light", p2: false, p3: true, (bool flag) =>
		{
			LockUITask.HideLockUI();
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, bool p3)
	{
		StaticActor = p1;
		m_charId = p1._0024IJC();
		UnitInfoConf = p2;
		if (p3)
		{
			TargetLevel = p2.UnitLevelInfos.Count;
		}
		if (TargetLevel > p2.UnitLevelInfos.Count)
		{
			Debug.LogError("divineweapon oneupgrade level error");
		}
		ShowInternal(p2);
	}

	private void ShowInternal(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		StaticActor._0024vOd()._0024wmd();
		int p2 = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(p2);
		if (levelConf == null)
		{
			Debug.LogError("in ShowInternal, levelConf error!，UnitId is " + p1.ID + "   level is " + p2);
			return;
		}
		m_nameText.text = ConfigDataUtils._0024Shb(levelConf.NameStrKey);
		m_scrollRect.normalizedPosition = Vector2.one;
		m_slotSmall.SetActiveSafely(p2: false);
		m_slotCenter.SetActiveSafely(p2: false);
		m_slotBig.SetActiveSafely(p2: false);
		m_slotCenter.SetActiveSafely(p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit);
		if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			m_slotSmall.SetActiveSafely(p2: true);
			m_smallIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_smallIconText.text = TargetLevel + "/" + DivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count;
			CommonUIStateController component = m_slotSmall.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((DivineWeaponEnhanceUnitInfo.Level > 0) ? "Normal" : "Gray");
			}
		}
		else if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
		{
			m_slotBig.SetActiveSafely(p2: true);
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
			m_slotCenter.SetActiveSafely(p2: true);
			m_centerIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_centerIconGrayImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			CommonUIStateController component3 = m_slotCenter.GetComponent<CommonUIStateController>();
			if ((bool)component3)
			{
				component3.SetToUIStateExtra((StaticActor._0024ApC() == 0) ? "Gray" : "Normal");
			}
		}
		m_quenchGroup.SetActiveSafely(p2: false);
		m_buttonGroup.SetActiveSafely(p2: false);
		m_lvGroup.SetActiveSafely(p2: false);
		m_doneGroup.SetActiveSafely(p2: false);
		m_titlePatternImage.SetActiveSafely(p2: false);
		ShowProp(p1);
		ShowMat();
	}

	private void ShowMat()
	{
		m_quenchGroup.SetActiveSafely(p2: true);
		m_buttonGroup.SetActiveSafely(p2: true);
		m_titlePatternImage.SetActiveSafely(p2: true);
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		DivineWeaponEnhanceGroupType p = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int p2 = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(StaticActor, UnitInfoConf, ref p, ref p2);
		List<ItemInfo> list = gamePlayer._0024WND(m_charId, p, p2, TargetLevel);
		list.Sort((ItemInfo itemInfo2, ItemInfo itemInfo3) => itemInfo2.ItemId - itemInfo3.ItemId);
		ItemInfo p3 = null;
		bool flag = false;
		int num = 0;
		m_batchExchangeMaterials.Clear();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2).ItemId == 402022001)
			{
				p3 = list.get_Item(num2);
				flag = true;
				continue;
			}
			WeaponItemBtnUIController weaponItemBtnUIController = m_materialItemPool.Refresh(num2 + (flag ? (-1) : 0), out var p4);
			if (p4)
			{
				weaponItemBtnUIController.EventOnItemClick += OnMatClick;
			}
			weaponItemBtnUIController.ShowView(list.get_Item(num2), m_charId);
			ItemInfo itemInfo = list.get_Item(num2);
			int num3 = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
			if (num3 < itemInfo.Count)
			{
				ItemInfo neededCommonExchangeMaterialCount = GetNeededCommonExchangeMaterialCount(itemInfo, out var p5);
				if (neededCommonExchangeMaterialCount != null)
				{
					m_needCommonItemInfo = neededCommonExchangeMaterialCount;
					num += neededCommonExchangeMaterialCount.Count;
					m_batchExchangeMaterials.Add(new BlackJack.UtilityTools.Tuple<ItemInfo, int, int>(neededCommonExchangeMaterialCount, p5, itemInfo.Count - num3));
				}
			}
		}
		UpdateCompleteInfo(m_needCommonItemInfo.ItemId, num);
		m_qirenMatTran.SetActiveSafely(flag);
		if (flag)
		{
			m_qirenMat.ShowView(p3, m_charId);
		}
		m_materialItemPool.DeactiveFrom(list.Count + (flag ? (-1) : 0));
		int p6 = 0;
		bool flag2 = GameStaticVar.gamePlayer._0024VND(m_charId, p, p2, TargetLevel, out p6);
		CommonUIStateController component = m_confirmButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		}
	}

	private void ShowProp(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		m_propItemPool.Deactive();
		m_descText1.SetActiveSafely(p2: false);
		m_descText2.SetActiveSafely(p2: false);
		if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer == null)
			{
				return;
			}
			DivineWeaponEnhanceGroupType p2 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
			int p3 = 0;
			ArtifactUtils.GetEnhanceGroupTypAndIndex(StaticActor, UnitInfoConf, ref p2, ref p3);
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
					m_propItemPool.Allocate(out var _).ShowProp(p1: true, value.Elem1, value.Elem3, value.Elem2, value.Elem3 != 0);
				}
				return;
			}
		}
		if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
		{
			int num = (IsLock ? 1 : StaticActor._0024ApC());
			num = ((num <= 0) ? 1 : num);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf2 = DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
			m_descText1.SetActiveSafely(p2: true);
			m_descText1.text = ConfigDataUtils._0024Shb(levelConf2.DescStrKey);
		}
		else
		{
			int p5 = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf3 = DivineWeaponEnhanceUnitInfo.GetLevelConf(p5);
			m_descText1.SetActiveSafely(p2: true);
			m_descText1.text = ConfigDataUtils._0024Shb(levelConf3.DescStrKey);
		}
	}

	private void UpdateCompleteInfo(int p1, int p2)
	{
		m_completeGroup.SetActiveSafely(p2 > 0);
		if (p1 > 0 && p2 > 0)
		{
			int num = GameStaticVar.gamePlayer._0024Sud(p1, ItemType.ItemType_Material);
			UIUtility.SetItemIcon(m_completeItemImg, p1);
			string p3 = ((num >= p2) ? $"<color=#23ED7DFF>{p2}</color>/{num}" : $"<color=#F31B19FF>{p2}</color>/{num}");
			m_completeItemCount.SetTextSafely(p3);
		}
	}

	private void OnCompleteBtnClick()
	{
		if (m_batchExchangeMaterials.Count <= 0)
		{
			return;
		}
		if (m_batchExchangeMaterials.Sum((BlackJack.UtilityTools.Tuple<ItemInfo, int, int> p1) => p1.Item1.Count) > GameStaticVar.gamePlayer._0024Sud(m_batchExchangeMaterials.get_Item(0).Item1.ItemId, m_batchExchangeMaterials.get_Item(0).Item1.ItemType))
		{
			TipWindowUITask.ShowTipWindow(5603, TipWindowUITask.TipType.Normal);
		}
		else if (ActionOnBatchExchangeMaterial != null)
		{
			ActionOnBatchExchangeMaterial(m_batchExchangeMaterials.Select((BlackJack.UtilityTools.Tuple<ItemInfo, int, int> p1) => new UTuple<int, int>(p1.Item2, p1.Item3)).ToList());
		}
	}

	private void OnCompleteItemBtnClick()
	{
		if (m_needCommonItemInfo != null)
		{
			CommonUITask.Instance.ShowItemDescView(m_needCommonItemInfo.ItemType, m_needCommonItemInfo.ItemId, m_completeItemBtn.gameObject);
		}
	}

	private void OnMatClick(ItemInfo p1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(p1.ItemType, p1.ItemId, p1.Count);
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

	private ItemInfo GetNeededCommonExchangeMaterialCount(ItemInfo p1, out int p2)
	{
		p2 = 0;
		List<GetPathData> itemPathDataList = UIUtility.GetItemPathDataList(p1.ItemId, p1.ItemType);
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
			int num = p1.Count - GameStaticVar.gamePlayer._0024tud(p1.ItemType, p1.ItemId);
			if (num > 0)
			{
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(item.ID);
				if (configDataExchangeStoreItemInfo != null && configDataExchangeStoreItemInfo.NeedItems.Count != 0)
				{
					ItemInfo itemInfo = configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Copy();
					p2 = item.ID;
					itemInfo.Count = num * configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count;
					return itemInfo;
				}
			}
		}
		return null;
	}
}
