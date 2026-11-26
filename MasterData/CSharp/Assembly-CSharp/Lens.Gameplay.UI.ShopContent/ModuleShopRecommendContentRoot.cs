using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendContentRoot : UIModule
{
	private const string DYNAMIC_SHOP_CONTENT = "dynamic_shop_content";

	private LDynamicModule m_dynamicShopContent;

	private static readonly Dictionary<string, Action<LDynamicModule, UIEntity, string, string, int>> s_loaders;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dynamicShopContent = bind.GetComponent<LDynamicModule>("dynamic_shop_content");
	}

	static ModuleShopRecommendContentRoot()
	{
		s_loaders = new Dictionary<string, Action<LDynamicModule, UIEntity, string, string, int>>();
		Type typeFromHandle = typeof(MoudleShopRecommendBase);
		Type[] types = typeof(ModuleShopRecommendContentRoot).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsClass && !type.IsAbstract && typeFromHandle.IsAssignableFrom(type) && type.GetConstructor(Type.EmptyTypes) != null)
			{
				RegisterModule(type);
			}
		}
	}

	private static void RegisterModule(Type moduleType)
	{
		(typeof(ModuleShopRecommendContentRoot).GetMethod("Register", BindingFlags.Static | BindingFlags.NonPublic)?.MakeGenericMethod(moduleType))?.Invoke(null, null);
	}

	private static void Register<T>() where T : MoudleShopRecommendBase, new()
	{
		string name = typeof(T).Name;
		s_loaders.set_Item(name, (Action<LDynamicModule, UIEntity, string, string, int>)((LDynamicModule dm, UIEntity p, string mn, string path, int sumTabId) =>
		{
			dm.SetCurrentModule(p, mn, path, ELPrefabLoadType.ForceSync, (T m) =>
			{
				m?.OnSumTabChanged(sumTabId);
			});
		}));
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SwitchToRecommendBySumTab(int sumTabId)
	{
		if (m_dynamicShopContent == null)
		{
			return;
		}
		if (sumTabId < 0)
		{
			m_dynamicShopContent.SetCurrentModule(null);
			return;
		}
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(sumTabId);
		string[] modulePath = data.modulePath;
		string text = string.Empty;
		if (modulePath != null && modulePath.Length != 0)
		{
			text = modulePath[0];
		}
		if (string.IsNullOrEmpty(text))
		{
			m_dynamicShopContent.SetCurrentModule(null);
		}
		else if (parent is UIEntity arg)
		{
			string moduleNameByType = GetModuleNameByType(data.type);
			string moduleNameFromPath = GetModuleNameFromPath(text);
			if (s_loaders.TryGetValue(moduleNameByType, out var value))
			{
				value(m_dynamicShopContent, arg, moduleNameFromPath, text, sumTabId);
				return;
			}
			MJLog.LogError("[ModuleShopRecommendContentRoot] 未知模块类型: {0}，prefabPath={1}。请确保模块继承 MoudleShopRecommendBase ", moduleNameByType, text, ELogModule.UIMgr);
			m_dynamicShopContent.SetCurrentModule(null);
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

	private string GetModuleNameByType(int type)
	{
		return StoreManager.GetStore<ShopStore>().GetRecommendModuleName((DataConst.ShopRecommendType)type);
	}
}
