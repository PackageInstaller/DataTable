using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuUIController : UIControllerBase
{
	public Action<SoulItemInfo> EventOnDeleteBtnClick;

	public Action<CommonItemIconUIController> EventOnItemTipClick;

	public Action<PropertiesId> EventOnLockPropBtnClick;

	public Action<int, int> EventOnItemGetApproach;

	public Action EventOnSuHunBtnClick;

	private List<int> m_propList = new List<int>();

	private GameObjectPool<SoulSuItemCtrl> m_itemPool = new GameObjectPool<SoulSuItemCtrl>();

	private GameObjectPool<SoulSuPropItemCtrl> m_pool = new GameObjectPool<SoulSuPropItemCtrl>();

	private ItemInfo m_materialInfo = new ItemInfo();

	private List<int> m_keepList;

	private SoulMergeSuHunPanelData m_suhunData;

	[AutoBind("./ConsumePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_consumeGroup;

	[AutoBind("./ConsumePanel/SuHunButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_suHunButton;

	[AutoBind("./ConsumePanel/SuHunButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suHunButtonCtrl;

	[AutoBind("./InsetResult/DescGroup/Item/ModeButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suHunTipText;

	[AutoBind("./ConsumePanel/CostGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_materialBtn;

	[AutoBind("./ConsumePanel/CostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ConsumePanel/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./InsetResult/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_materialStateCtrl;

	[AutoBind("./InsetResult/DescGroup/Item/ScrollView/Viewport/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./InsetResult/DescGroup/Item/ScrollView/Viewport/ItemGroup/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_propItem;

	[AutoBind("./InsetResult/DescGroup/Item/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chooseButton;

	[AutoBind("./InsetResult/DescGroup/Item/ModeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_modeButton;

	[AutoBind("./InsetResult/DescGroup/Item/ModeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modeStateCtrl;

	[AutoBind("./BgGroup/ScrollView/Viewport/SlotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotGroup;

	[AutoBind("./BgGroup/ScrollView/Viewport/SlotGroup/SlotItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotItem;

	public void ShowView(SoulMergeSuHunPanelData p1, SoulFilterPlanUIData p2)
	{
		m_suhunData = p1;
		int num = p1.MaterialCount();
		UpdateMaterialState(p1, p2);
		m_propList.Clear();
		if (num > 0)
		{
			foreach (KeyValuePair<int, int> item in p1.PropDic)
			{
				m_propList.Add(item.Key);
			}
			for (int i = 0; i < p1.MarkPropList.Count; i++)
			{
				if (!m_propList.Contains(p1.MarkPropList.get_Item(i)))
				{
					m_propList.Add(p1.MarkPropList.get_Item(i));
				}
			}
			m_propList.Sort((int num7, int num8) =>
			{
				int propNum = p1.GetPropNum(num7);
				int propNum2 = p1.GetPropNum(num8);
				if (propNum != propNum2)
				{
					return propNum2 - propNum;
				}
				bool flag = p1.IsPropLock((PropertiesId)num7);
				bool flag2 = p1.IsPropLock((PropertiesId)num8);
				return (flag != flag2) ? ((!flag) ? 1 : (-1)) : (num7 - num8);
			});
		}
		for (int num2 = 0; num2 < m_propList.Count; num2++)
		{
			SoulSuPropItemCtrl soulSuPropItemCtrl = m_pool.Refresh(num2, out var p3);
			int p4 = m_propList.get_Item(num2);
			if (p3)
			{
				soulSuPropItemCtrl.EventOnLockPropBtnClick = OnLockButtonClick;
			}
			soulSuPropItemCtrl.ShowView((PropertiesId)p4, p1);
		}
		m_pool.DeactiveFrom(m_propList.Count);
		m_chooseButton.SetActiveSafely(p1.MaterialList.Count > 0);
		int num3 = Mathf.Min(p1.LockPropList().Count, p1.GetMaxLockCount());
		int num4 = Mathf.Max(num3, p1.GetMinLockCount());
		ConfigDataSoulSuhunLockMaterialInfo configDataSoulSuhunLockMaterialInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunLockMaterialInfo(num4);
		ConfigDataSoulSuhunSlimModeInfo configDataSoulSuhunSlimModeInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunSlimModeInfo(num4);
		if (configDataSoulSuhunLockMaterialInfo == null || configDataSoulSuhunSlimModeInfo == null)
		{
			Debug.LogError("soulsu lock prop num error ", num4);
		}
		List<ItemInfo> list = GameStaticVar.gamePlayer._0024ejD(num4, p1.SoulTemplateId, p1.IsSlimMode, out var _);
		if (list == null)
		{
			list = new List<ItemInfo>(1);
		}
		if (list.Count < 1)
		{
			list.Add(p1.IsSlimMode ? configDataSoulSuhunSlimModeInfo.Material.get_Item(0) : configDataSoulSuhunLockMaterialInfo.Material.get_Item(0));
		}
		List<ItemInfo> list2 = ((list.Count <= 1) ? list : BagItemHelper._0024XmB(list));
		p1.SetUseMaterialList(list2);
		ItemInfo itemInfo = list2.get_Item(0);
		int num5 = 0;
		foreach (ItemInfo item2 in list2)
		{
			num5 += item2.Count;
		}
		m_consumeGroup.SetActiveSafely(p2: true);
		m_materialInfo.ItemId = itemInfo.ItemId;
		m_materialInfo.ItemType = itemInfo.ItemType;
		m_materialInfo.Count = num5;
		int num6 = 0;
		foreach (ItemInfo item3 in list2)
		{
			num6 += GameStaticVar.gamePlayer._0024Sud(item3.ItemId, item3.ItemType);
		}
		m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(itemInfo.ItemId, itemInfo.ItemType));
		string arg;
		if (num6 >= num5 && list2.Count > 1)
		{
			arg = UIUtility.AddColorTag(num6.ToString(), "#F9A307");
		}
		else
		{
			arg = ((num6 >= num5) ? num6.ToString() : UIUtility.AddColorTag(num6.ToString()));
		}
		m_valueText.text = $"{arg}/{num5}";
		m_suHunButton.interactable = true;
		m_suHunButtonCtrl.SetToUIStateExtra((num3 > 0) ? "Normal" : "Grey");
		m_modeStateCtrl.SetToUIStateExtra(p1.IsSlimMode ? "Easy" : "Normal");
		int minLockCount = p1.GetMinLockCount();
		string arg2 = ((num3 < minLockCount) ? "#F43028" : "#91725A");
		m_suHunTipText.text = string.Format(StringTableId.StringTableId_OB69SoulDuanHunPropNum.GetString(), arg2, num3, minLockCount);
	}

	public void UpdateMaterialState(SoulMergeSuHunPanelData p1, SoulFilterPlanUIData p2)
	{
		int maxConsumeCount = ConfigDataSoulSuhunConstInfo.GetConstInfo().MaxConsumeCount;
		int num = p1.MaterialCount();
		if (p2 != null)
		{
			SoulFilterPlanFilterUIUtil.GetFilterKeepPropIds(p2.DicFilterValues, ref m_keepList);
		}
		for (int i = 0; i < maxConsumeCount; i++)
		{
			SoulSuItemCtrl soulSuItemCtrl = m_itemPool.Refresh(i, out var p3);
			if (p3)
			{
				soulSuItemCtrl.EventOnItemTipClick = OnItemTipBtnClick;
				soulSuItemCtrl.EventOnDeleteBtnClick = OnItemDeleteBtnClick;
			}
			SoulItemInfo p4 = ((i < num) ? GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(p1.MaterialList.get_Item(i)) : null);
			soulSuItemCtrl.ShowView(p4, p1.MarkPropList, m_keepList);
		}
		m_itemPool.DeactiveFrom(maxConsumeCount);
		m_materialStateCtrl.SetToUIStateExtra((num > 0) ? "Normal" : "None");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_propItem.gameObject, m_itemGroup);
		m_propItem.SetActiveSafely(p2: false);
		m_itemPool.Setup(m_slotItem.gameObject, m_slotGroup);
		m_slotItem.SetActiveSafely(p2: false);
		m_materialBtn.onClick.AddListener(OnMaterialBtnClick);
		m_suHunButton.onClick.AddListener(OnSuHunBtnClick);
	}

	private void OnItemDeleteBtnClick(SoulItemInfo p1)
	{
		if (EventOnDeleteBtnClick != null)
		{
			EventOnDeleteBtnClick(p1);
		}
	}

	private void OnItemTipBtnClick(CommonItemIconUIController p1)
	{
		if (EventOnItemTipClick != null)
		{
			EventOnItemTipClick(p1);
		}
	}

	private void OnLockButtonClick(PropertiesId p1)
	{
		if (EventOnLockPropBtnClick != null)
		{
			EventOnLockPropBtnClick(p1);
		}
	}

	private void OnMaterialBtnClick()
	{
		if (EventOnItemGetApproach != null)
		{
			EventOnItemGetApproach(m_materialInfo.ItemId, m_materialInfo.Count);
		}
	}

	private void OnSuHunBtnClick()
	{
		if ((m_suhunData == null || Mathf.Min(m_suhunData.LockPropList().Count, m_suhunData.GetMaxLockCount()) == 0) && m_suhunData != null)
		{
			if (m_suhunData.IsSlimMode)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OB69SoulDuanHunNoPropSlim);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OB69SoulDuanHunNoProp);
			}
		}
		else if (EventOnSuHunBtnClick != null)
		{
			EventOnSuHunBtnClick();
		}
	}
}
