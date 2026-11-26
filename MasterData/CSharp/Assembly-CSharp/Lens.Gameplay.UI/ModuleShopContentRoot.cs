using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.ShopContent;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleShopContentRoot : UIModule
{
	private const string DYNAMIC_SHOP_CONTENT = "dynamic_shop_content";

	private int m_prevSumTabId;

	private LDynamicModule m_dynamicModule;

	public override void Created()
	{
		m_dynamicModule = bind.Get<LDynamicModule>("dynamic_shop_content") ?? gameObject.GetComponentInChildren<LDynamicModule>();
		if (m_dynamicModule == null)
		{
			Debug.LogError("[ModuleShopContentRoot] LDynamicModule not found. Ensure UIBinding has node 'dynamic_shop_content' with LDynamicModule.");
		}
		m_dynamicModule.AddToggleModuleDef("ModuleShopRecommend", "UI/Pages/SpecialShop/moduleShopRecommend");
		m_dynamicModule.AddToggleModuleDef("ModuleShopGift", "UI/Pages/SpecialShop/ModuleShopGift");
		m_dynamicModule.AddToggleModuleDef("ModuleShopSpecialGift", "UI/Pages/SpecialShop/ModuleShopSpecialGift");
		m_dynamicModule.AddToggleModuleDef("ModuleShopExchange", "UI/Pages/SpecialShop/ModuleShopExchange");
		m_dynamicModule.AddToggleModuleDef("ModuleShopDiamond", "UI/Pages/SpecialShop/moduleShopDiamond");
		m_dynamicModule.AddToggleModuleDef("ModuleShopFashion", "UI/Pages/SpecialShop/moduleShopFashion");
		m_dynamicModule.AddToggleModuleDef("ModuleShopPetFashion", "UI/Pages/SpecialShop/moduleShopPetFashion");
		m_dynamicModule.AddToggleModuleDef("ModuleShopPlayerFashion", "UI/Pages/SpecialShop/moduleShopPlayerFashion");
		m_dynamicModule.AddToggleModuleDef("ModuleShopVehicleFashion", "UI/Pages/SpecialShop/moduleShopVehicleFashion");
	}

	public void SwitchToShopBySumTab(int sumTabId)
	{
		if (m_dynamicModule == null)
		{
			return;
		}
		if (sumTabId < 0)
		{
			m_dynamicModule.SetCurrentModule(null);
			return;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		string value;
		int moduleType;
		if (store.IsShopMall(sumTabId))
		{
			store.ChangeMallShopIdStaticPoint(m_prevSumTabId, sumTabId);
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(sumTabId, showErrorTips: false);
			value = data.modulePath[0];
			moduleType = data.moduleType;
		}
		else
		{
			int shopGroupIdByShopId = TDMallShopGroupTable.GetShopGroupIdByShopId(m_prevSumTabId);
			int shopGroupIdByShopId2 = TDMallShopGroupTable.GetShopGroupIdByShopId(sumTabId);
			store.ChangeNoneMallShopIdStaticPoint(m_prevSumTabId, sumTabId, shopGroupIdByShopId, shopGroupIdByShopId2);
			TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(sumTabId, showErrorTips: false);
			value = data2.modulePath[0];
			moduleType = data2.moduleType;
		}
		if (string.IsNullOrEmpty(value))
		{
			m_dynamicModule.SetCurrentModule(null);
			return;
		}
		ShowModule(sumTabId, moduleType);
		if (m_prevSumTabId != 0)
		{
			store.TryCleanShopReddot(m_prevSumTabId);
		}
		m_prevSumTabId = sumTabId;
	}

	private void ShowModule(int shopId, int mallType)
	{
		switch (mallType)
		{
		case 1:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopRecommend", ELPrefabLoadType.ForceSync, (ModuleShopRecommend module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 2:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopGift", ELPrefabLoadType.ForceSync, (ModuleShopGift module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 3:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopSpecialGift", ELPrefabLoadType.ForceSync, (ModuleShopSpecialGift module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 4:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopExchange", ELPrefabLoadType.ForceSync, (ModuleShopExchange module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 5:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopDiamond", ELPrefabLoadType.ForceSync, (ModuleShopDiamond module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 6:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopFashion", ELPrefabLoadType.ForceSync, (ModuleShopFashion module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 7:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopPetFashion", ELPrefabLoadType.ForceSync, (ModuleShopPetFashion module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 8:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopPlayerFashion", ELPrefabLoadType.ForceSync, (ModuleShopPlayerFashion module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		case 9:
			m_dynamicModule.SetCurrentModuleByKey(this, "ModuleShopVehicleFashion", ELPrefabLoadType.ForceSync, (ModuleShopVehicleFashion module) =>
			{
				module.OnSumTabChanged(shopId);
			});
			break;
		}
	}

	private static string GetModuleNameFromPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		path = path.TrimEnd('/', '\\');
		int num = Math.Max(path.LastIndexOf('/'), path.LastIndexOf('\\'));
		string text = ((num >= 0) ? path.Substring(num + 1) : path);
		if (text.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 7);
		}
		return text;
	}
}
