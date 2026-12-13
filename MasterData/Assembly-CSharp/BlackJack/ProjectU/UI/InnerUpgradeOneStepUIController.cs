using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeOneStepUIController : UIControllerBase
{
	private const string StrRed = "<color=#F31B19FF>{0}</color>/{1}";

	private const string StrGreen = "<color=#23ED7DFF>{0}</color>/{1}";

	public Action ActionOnCloseBtnClick;

	public Action<ItemInfo> ActionOnMaterialClick;

	public Action<int, int> ActionOnUpgradeClick;

	public Action<List<UTuple<int, int>>> ActionOnBatchExchangeMaterial;

	private readonly List<PropertiesId> m_maxedPropertiesIds = new List<PropertiesId>();

	private IStaticActor m_actor;

	private UpgradeCountSliderCtrl m_countSliderCtrl;

	private List<InnerForcePropertyItemUIController> m_propertyCtrlList = new List<InnerForcePropertyItemUIController>();

	private int m_autoExchangeCommonItemId;

	private List<BlackJack.UtilityTools.Tuple<ItemInfo, int, int>> m_batchExchangeMaterials = new List<BlackJack.UtilityTools.Tuple<ItemInfo, int, int>>();

	private GameObjectPool<CharacterInnerMatUIController> m_matPool = new GameObjectPool<CharacterInnerMatUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ConsumptionGroup/ImproveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upgradeBtn;

	[AutoBind("./Detail/ConsumptionGroup/ImproveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeBtnState;

	[AutoBind("./Detail/ConsumptionGroup/PatchingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchExchangeBtn;

	[AutoBind("./Detail/InternalForceGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forcePointParentFrom;

	[AutoBind("./Detail/InternalForceGroup/CostGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_forcePointParentTo;

	[AutoBind("./Detail/ConsumptionGroup/ScrollViewGroup/ViewPort/ItemCost", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialRoot;

	[AutoBind("./Detail/ConsumptionGroup/ScrollViewGroup/ViewPort/ItemCost/ItemImage1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_materialProto;

	[AutoBind("./Detail/ConsumptionGroup/ImproveTimesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sliderRoot;

	[AutoBind("./Detail/InternalForceGroup/DetailGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_property1;

	[AutoBind("./Detail/InternalForceGroup/DetailGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_property2;

	[AutoBind("./Detail/InternalForceGroup/DetailGroup/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_property3;

	[AutoBind("./Detail/InternalForceGroup/DetailGroup/Group4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_property4;

	[AutoBind("./Detail/ConsumptionGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonExchangeMaterialItem;

	[AutoBind("./Detail/ConsumptionGroup/PatchingButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonExchangeBtn;

	[AutoBind("./Detail/ConsumptionGroup/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_commonExchangeMaterialIcon;

	[AutoBind("./Detail/ConsumptionGroup/ItemGroup/MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_commonExchangeMaterialCount;

	public List<PropertiesId> MaxedPropertiesIds => m_maxedPropertiesIds;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_matPool.Setup(m_materialProto, m_materialRoot);
		m_countSliderCtrl = GameObjectUtility.AddControllerToGameObject<UpgradeCountSliderCtrl>(m_sliderRoot);
		m_countSliderCtrl.ActionOnUpgradeCountChange = (int num) =>
		{
			FillForcePoint(num);
			FillProperties(num);
			FillMaterials(num);
		};
		m_propertyCtrlList.Clear();
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<InnerForcePropertyItemUIController>(m_property1));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<InnerForcePropertyItemUIController>(m_property2));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<InnerForcePropertyItemUIController>(m_property4));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<InnerForcePropertyItemUIController>(m_property3));
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_upgradeBtn.AddClickListener(OnUpgradeBtnClick);
		m_batchExchangeBtn.AddClickListener(OnBatchExchangeBtnClick);
	}

	public void ShowUI(int _1)
	{
		m_actor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		int num = m_actor._0024bHd();
		m_countSliderCtrl.UpdateSliderInfo(m_countSliderCtrl.UpgradeCount, num);
		FillForcePoint(m_countSliderCtrl.UpgradeCount);
		FillProperties(m_countSliderCtrl.UpgradeCount);
		FillMaterials(m_countSliderCtrl.UpgradeCount);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void RefreshMaterials()
	{
		FillMaterials(m_countSliderCtrl.UpgradeCount);
	}

	private void FillForcePoint(int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = m_actor._0024yhd();
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_forcePointParentFrom.gameObject, characterInnerForceInfo.Point);
		int num = characterInnerForceInfo.Point + _1 * 2;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_forcePointParentTo.gameObject, (num <= 2) ? 2 : Math.Min(num, 6));
	}

	private void FillProperties(int _1)
	{
		m_maxedPropertiesIds.Clear();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_actor._0024QeC());
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId);
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		CharacterInnerForceInfo characterInnerForceInfo = m_actor._0024yhd();
		for (int i = 0; i < m_propertyCtrlList.Count; i++)
		{
			if (i >= configDataInnerForceRefinedTemplateInfo.TotalProperties.Count)
			{
				m_propertyCtrlList.get_Item(i).UpdateView(PropertiesId.PropertiesId_Level, 0, 0, 0, _1: false);
				continue;
			}
			CommonPropertyInfo commonPropertyInfo = configDataInnerForceRefinedTemplateInfo.TotalProperties.get_Item(i);
			int val = (int)Math.Ceiling((double)commonPropertyInfo.Value * 1.0 * (double)_1 * (double)configDataConfigableConstInt / 10000.0);
			characterInnerForceInfo.TotalProperties.TryGetValue(commonPropertyInfo.Id, out var value);
			int num = Math.Min(val, commonPropertyInfo.Value - value);
			m_propertyCtrlList.get_Item(i).UpdateView(commonPropertyInfo.Id, value, num, commonPropertyInfo.Value, _1: true);
			if (num <= 0)
			{
				m_maxedPropertiesIds.Add(commonPropertyInfo.Id);
			}
		}
	}

	private void FillMaterials(int _1)
	{
		int num = 0;
		int num2 = 0;
		m_matPool.Deactive();
		m_batchExchangeMaterials.Clear();
		foreach (ItemInfo item in (from itemInfo in m_actor._0024cHd(_1)
			orderby ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId).RewardSortIndex descending
			select itemInfo).ToList())
		{
			CharacterInnerMatUIController characterInnerMatUIController = m_matPool.Allocate();
			characterInnerMatUIController.ShowView(m_actor._0024QeC(), item);
			characterInnerMatUIController.OnEventProp = (CharacterInnerMatUIController characterInnerMatUIController2) =>
			{
				if (ActionOnMaterialClick != null)
				{
					ActionOnMaterialClick(characterInnerMatUIController2.ItemInfo);
				}
			};
			int num3 = GameStaticVar.gamePlayer._0024nOd(item.ItemType, item.ItemId);
			if (num3 < item.Count)
			{
				ItemInfo neededCommonExchangeMaterialCount = GetNeededCommonExchangeMaterialCount(item, out var _2);
				if (neededCommonExchangeMaterialCount != null)
				{
					num += neededCommonExchangeMaterialCount.Count;
					num2 = neededCommonExchangeMaterialCount.ItemId;
					m_batchExchangeMaterials.Add(new BlackJack.UtilityTools.Tuple<ItemInfo, int, int>(neededCommonExchangeMaterialCount, _2, item.Count - num3));
				}
			}
		}
		m_commonExchangeMaterialItem.SetActiveSafely(num > 0);
		m_commonExchangeBtn.SetActiveSafely(num > 0);
		int num4 = GameStaticVar.gamePlayer._0024MOd(num2, ItemType.ItemType_Material);
		UIUtility.SetItemIcon(m_commonExchangeMaterialIcon, num2);
		string text = ((num4 >= num) ? $"<color=#23ED7DFF>{num}</color>/{num4}" : $"<color=#F31B19FF>{num}</color>/{num4}");
		m_commonExchangeMaterialCount.SetTextSafely(text);
		bool flag = GameStaticVar.gamePlayer._0024RHD(m_actor._0024QeC(), _1, out var _);
		if (m_upgradeBtnState != null)
		{
			m_upgradeBtnState.SetToUIStateExtra(flag ? "Normal" : "Gray");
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

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnUpgradeBtnClick()
	{
		if (ActionOnUpgradeClick != null)
		{
			ActionOnUpgradeClick(m_actor._0024QeC(), m_countSliderCtrl.UpgradeCount);
		}
	}

	private void OnBatchExchangeBtnClick()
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
}
