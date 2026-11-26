using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class UIModulesCtrl
{
	private readonly Vector2 HIDE_POS = new Vector2(10000f, 10000f);

	private static Transform s_asyncInstantiateRoot;

	public Dictionary<string, UISubModule> curModules;

	public Dictionary<int, List<SubModuleParam>> states;

	public int curState;

	private readonly IUIEntity m_parent;

	private UIModulesUnlockMgr m_uiModulesUnlockMgr;

	private List<string> m_dirtyModules;

	public bool isDestroyImm;

	public EUIStatus status;

	public UIModulesCtrl(IUIEntity parent)
	{
		m_parent = parent;
	}

	public void Init()
	{
		m_uiModulesUnlockMgr = new UIModulesUnlockMgr();
		curModules = new Dictionary<string, UISubModule>();
		states = new Dictionary<int, List<SubModuleParam>>();
		curState = 0;
	}

	public void InitSubModules(int state)
	{
		curState = state;
	}

	public void AddSubModule(int state, string uiName, Transform parent, Type type = null, UIModuleOptions options = null, BaseUIModulesUnlock uiModulesUnlock = null)
	{
		if ((DebugCmdManager.blockBattleUI && (state & 0x8000) != 0) || (DebugCmdManager.blockSystemUI && (state & 0x8000) == 0))
		{
			return;
		}
		if (!states.TryGetValue(state, out var value))
		{
			value = new List<SubModuleParam>();
			states.Add(state, value);
		}
		if (type == null)
		{
			type = typeof(UILuaModule);
		}
		if (uiModulesUnlock != null)
		{
			if (!m_uiModulesUnlockMgr.DicModuleUnlocks.ContainsKey(uiName))
			{
				uiModulesUnlock.TryFillModuleName(uiName);
				m_uiModulesUnlockMgr.Register(uiName, uiModulesUnlock);
				uiModulesUnlock.InjectDependencies(SetModuleDirty);
				if (m_dirtyModules == null)
				{
					m_dirtyModules = new List<string>();
				}
			}
			else
			{
				uiModulesUnlock.Destroy();
			}
		}
		value.Add(new SubModuleParam
		{
			uiName = uiName,
			uiParent = parent,
			uiType = type,
			uiOptions = options
		});
	}

	public void OpenSubModulesByIndex(int index, Action callBack = null, bool isForceSync = false)
	{
		if (curState.Equals(index))
		{
			return;
		}
		Span<int> stateList = stackalloc int[states.Count];
		int subModulesStateByIndex = GetSubModulesStateByIndex(curState, ref stateList);
		curState = index;
		Span<int> stateList2 = stackalloc int[states.Count];
		int subModulesStateByIndex2 = GetSubModulesStateByIndex(curState, ref stateList2);
		RangeEnumerator enumerator = (0..subModulesStateByIndex).GetEnumerator();
		while (enumerator.MoveNext())
		{
			int current = enumerator.Current;
			bool flag = true;
			int num = stateList.get_Item(current);
			RangeEnumerator enumerator2 = (0..subModulesStateByIndex2).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				int current2 = enumerator2.Current;
				int num2 = stateList2.get_Item(current2);
				if (num == num2)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			foreach (SubModuleParam item in states.get_Item(num))
			{
				CloseSubModule(item.uiName, isDestroyImm);
			}
		}
		enumerator = (0..subModulesStateByIndex2).GetEnumerator();
		while (enumerator.MoveNext())
		{
			int current3 = enumerator.Current;
			bool flag2 = true;
			int num3 = stateList2.get_Item(current3);
			RangeEnumerator enumerator2 = (0..subModulesStateByIndex).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				int current4 = enumerator2.Current;
				if (stateList.get_Item(current4) == num3)
				{
					flag2 = false;
					break;
				}
			}
			if (!flag2)
			{
				foreach (SubModuleParam item2 in states.get_Item(num3))
				{
					if (GetSubModule(item2.uiName) == null)
					{
						if (m_uiModulesUnlockMgr.IsModuleUnlocked(item2.uiName))
						{
							OpenSubModule(item2.uiName, item2.uiType, item2.uiParent, ResolveModuleOptions(item2), callBack, isForceSync);
						}
					}
					else
					{
						RefreshSubModule(item2.uiName, index);
					}
				}
				continue;
			}
			foreach (SubModuleParam item3 in states.get_Item(num3))
			{
				if (m_uiModulesUnlockMgr.IsModuleUnlocked(item3.uiName))
				{
					try
					{
						OpenSubModule(item3.uiName, item3.uiType, item3.uiParent, ResolveModuleOptions(item3), callBack, isForceSync);
					}
					catch (Exception ex)
					{
						MJLog.LogError("OpenSubModule failed: {0}, error: {1}", item3.uiName, ex.Message);
					}
				}
			}
		}
	}

	public void CloseSubModulesByIndex(int index)
	{
		foreach (KeyValuePair<int, List<SubModuleParam>> state in states)
		{
			if ((state.Key & curState) == 0)
			{
				continue;
			}
			foreach (SubModuleParam item in state.Value)
			{
				CloseSubModule(item.uiName, isDestroyImm);
			}
		}
	}

	[Obsolete("尽量用 GetSubModulesStateByIndex")]
	private List<SubModuleParam> GetSubModulesByIndex(int index)
	{
		List<SubModuleParam> list = new List<SubModuleParam>();
		foreach (KeyValuePair<int, List<SubModuleParam>> state in states)
		{
			if ((state.Key & index) <= 0)
			{
				continue;
			}
			foreach (SubModuleParam item in state.Value)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private int GetSubModulesStateByIndex(int index, ref Span<int> stateList)
	{
		int result = 0;
		foreach (int key in states.Keys)
		{
			if ((key & index) > 0)
			{
				stateList.get_Item(result++) = key;
			}
		}
		return result;
	}

	public UISubModule GetSubModule(string uiName)
	{
		if (!curModules.TryGetValue(uiName, out var value))
		{
			return null;
		}
		return value;
	}

	private UIModuleOptions ResolveModuleOptions(SubModuleParam item)
	{
		return m_uiModulesUnlockMgr.GetModuleOptions(item.uiName) ?? item.uiOptions;
	}

	public void OpenSubModule(string name, Type uiType, Transform parent, UIModuleOptions options = null, Action callBack = null, bool isForceSync = false)
	{
		if (ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 4) && (uiType == typeof(ModuleBattleCombo) || uiType == typeof(ModuleBattleComboMobile)))
		{
			return;
		}
		UISubModule subModule = GetSubModule(name);
		if (subModule != null && subModule.obj != null)
		{
			subModule.isActive = true;
			if (!subModule.obj.activeSelf)
			{
				subModule.obj.SetActive(value: true);
			}
			if (subModule.hasCachedPos)
			{
				(subModule.obj.transform as RectTransform).anchoredPosition = subModule.cachedPos;
				subModule.obj.transform.localScale = subModule.cachedScale;
				subModule.hasCachedPos = false;
			}
			if (subModule.script != null)
			{
				subModule.script.SetOptions(options);
			}
			RunBevOpen(subModule.script, doTransition: true);
		}
		else
		{
			if (subModule == null)
			{
				curModules.Add(name, new UISubModule());
			}
			curModules.get_Item(name).isActive = true;
			LoadChidPrefabAsync(name, uiType, parent, options, callBack, isForceSync);
		}
	}

	public void RefreshSubModule(string uiName, int newState)
	{
		_ = GetSubModule(uiName)?.script;
	}

	public void CloseSubModule(string uiName, bool isDestroyImm = false)
	{
		UISubModule subModule = GetSubModule(uiName);
		if (subModule == null)
		{
			return;
		}
		if (subModule.obj != null)
		{
			if (subModule.isActive)
			{
				RunBevClose(subModule.script, !isDestroyImm);
				subModule.isActive = false;
				if (subModule.obj.transform is RectTransform rectTransform)
				{
					if (!subModule.hasCachedPos)
					{
						subModule.cachedPos = rectTransform.anchoredPosition;
						subModule.cachedScale = rectTransform.localScale;
						subModule.hasCachedPos = true;
					}
					rectTransform.anchoredPosition = HIDE_POS;
					rectTransform.localScale = Vector3.zero;
				}
			}
			if (isDestroyImm)
			{
				if (subModule.script != null)
				{
					UIEntityRegistry.ReleaseAndRemoveEntity(subModule.script);
				}
				if (subModule.obj != null)
				{
					PrefabManager.Instance.RecycleByLoader(subModule.obj);
				}
				curModules.Remove(uiName);
			}
		}
		else if (isDestroyImm)
		{
			curModules.Remove(uiName);
		}
		subModule.isActive = false;
	}

	private static Transform GetAsyncInstantiateRoot()
	{
		if (s_asyncInstantiateRoot == null)
		{
			GameObject gameObject = new GameObject("[UI Module Async Staging]", typeof(RectTransform));
			gameObject.SetActive(value: false);
			gameObject.transform.SetParent(UIManager.root, worldPositionStays: false);
			s_asyncInstantiateRoot = gameObject.transform;
		}
		return s_asyncInstantiateRoot;
	}

	public void LoadChidPrefabAsync(string uiName, Type uiType, Transform parent, UIModuleOptions options = null, Action callBack = null, bool isForceSync = false)
	{
		if (curModules.get_Item(uiName).isLoading)
		{
			return;
		}
		UISubModule loadingModule = curModules.get_Item(uiName);
		loadingModule.isLoading = true;
		bool instantiateAsync = !isForceSync && !Macro.isForceSyncLoadAsset && UIManager.isAsyncInstantiate;
		bool hasParent = (object)parent != null;
		UISubModuleCfg subModuleConfig = UIManager.moduleConfigMap.GetSubModuleConfig(uiName);
		Action<uint, GameObject> action = (uint instanceId, GameObject go) =>
		{
			if (go == null)
			{
				if (IsCurrentLoad())
				{
					loadingModule.isLoading = false;
				}
			}
			else if (!IsCurrentLoad())
			{
				PrefabManager.Instance.RecycleByLoader(go);
			}
			else
			{
				if (instantiateAsync)
				{
					go.transform.SetParent(parent, worldPositionStays: false);
					if (go == null || !IsCurrentLoad())
					{
						if (go != null)
						{
							PrefabManager.Instance.RecycleByLoader(go);
						}
						return;
					}
				}
				curModules.get_Item(uiName).obj = go;
				UIModule uIModule = UIEntityRegistry.CreateAndAddEntity(uiType, go, options, m_parent) as UIModule;
				if (go == null || !IsCurrentLoad())
				{
					if (uIModule != null && UIEntityRegistry.Contains(uIModule))
					{
						UIEntityRegistry.ReleaseAndRemoveEntity(uIModule);
					}
				}
				else
				{
					loadingModule.script = uIModule;
					if (!curModules.get_Item(uiName).isActive)
					{
						go.SetActive(value: false);
					}
					else
					{
						go.SetActive(value: true);
						if (uIModule is UILuaModule)
						{
							UIEntityRegistry.RunBevSystem(uIModule, EUIStatus.Hide);
							UIEntityRegistry.RunBevSystem(uIModule, EUIStatus.Closed);
						}
						RunBevOpen(uIModule, doTransition: true);
						callBack?.Invoke();
					}
				}
			}
		};
		if (isForceSync || Macro.isForceSyncLoadAsset)
		{
			GameObject gameObject = UIManager.uiLoader.Spawn(subModuleConfig.pfPath, parent, defaultActive: true, EAssetOperationModule.UI);
			if (gameObject == null && IsCurrentLoad())
			{
				_ = Time.realtimeSinceStartupAsDouble;
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>(subModuleConfig.pfPath, EAssetOperationModule.UI);
				try
				{
					if (assetOperation.Success && IsCurrentLoad())
					{
						gameObject = UIManager.uiLoader.Spawn(subModuleConfig.pfPath, parent, defaultActive: true, EAssetOperationModule.UI);
					}
				}
				finally
				{
					assetOperation.Dispose();
				}
			}
			action(0u, gameObject);
		}
		else
		{
			UIManager.uiLoader.SpawnAsync(subModuleConfig.pfPath, action, instantiateAsync ? GetAsyncInstantiateRoot() : parent, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"), instantiateAsync, setOriginAnchoredPosition: false, loadPrefabSync: false, isUI: true);
		}
		bool IsCurrentLoad()
		{
			if (curModules != null && curModules.TryGetValue(uiName, out var value) && value == loadingModule)
			{
				if (hasParent)
				{
					return parent != null;
				}
				return true;
			}
			return false;
		}
	}

	public void LoadDynamicSubModule(string uiName, string index, Type uiType, Transform parent, UIModuleOptions options = null)
	{
		string key = uiName + index;
		if (!curModules.ContainsKey(key))
		{
			curModules.Add(key, new UISubModule());
		}
		if (curModules.get_Item(key).isLoading)
		{
			return;
		}
		curModules.get_Item(key).isLoading = true;
		UISubModuleCfg subModuleConfig = UIManager.moduleConfigMap.GetSubModuleConfig(uiName);
		Action<uint, GameObject> action = (uint instanceId, GameObject go) =>
		{
			if (!(go == null))
			{
				if (!curModules.ContainsKey(key))
				{
					PrefabManager.Instance.RecycleByLoader(go);
				}
				else
				{
					curModules.get_Item(key).obj = go;
					UIModule uIModule = UIEntityRegistry.CreateAndAddEntity(uiType, go, options, m_parent) as UIModule;
					curModules.get_Item(key).script = uIModule;
					go.SetActive(value: true);
					RunBevOpen(uIModule, doTransition: true);
				}
			}
		};
		if (Macro.isForceSyncLoadAsset)
		{
			GameObject arg = UIManager.uiLoader.Spawn(subModuleConfig.pfPath, parent, defaultActive: true, EAssetOperationModule.UI);
			action(0u, arg);
		}
		else
		{
			UIManager.uiLoader.SpawnAsync(subModuleConfig.pfPath, action, parent, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"), UIManager.isAsyncInstantiate, setOriginAnchoredPosition: false, loadPrefabSync: false, isUI: true);
		}
	}

	public void CloseSubModule(string uiName, string index)
	{
		if (curModules.TryGetValue(uiName + index, out var value))
		{
			if (value.script != null)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(value.script);
			}
			if (value.obj != null)
			{
				PrefabManager.Instance.RecycleByLoader(value.obj);
			}
			curModules.Remove(uiName + index);
		}
	}

	public void CloseAllSubModules()
	{
		foreach (KeyValuePair<string, UISubModule> curModule in curModules)
		{
			CloseSubModule(curModule.Key);
		}
		m_uiModulesUnlockMgr.Destroy();
		curState = 0;
	}

	public void DestroyAllSubModules()
	{
		foreach (KeyValuePair<string, UISubModule> curModule in curModules)
		{
			if (curModule.Value.script != null && curModule.Value.isActive)
			{
				RunBevClose(curModule.Value.script);
				curModule.Value.isActive = false;
			}
			if (curModule.Value.script != null)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(curModule.Value.script);
			}
			if (curModule.Value.obj != null)
			{
				PrefabManager.Instance.RecycleByLoader(curModule.Value.obj);
			}
		}
		curModules.Clear();
		m_uiModulesUnlockMgr.Destroy();
		curState = 0;
	}

	public void SetModuleDirty(string moduleName)
	{
		if (!m_dirtyModules.Contains(moduleName))
		{
			m_dirtyModules.Add(moduleName);
		}
	}

	public bool Update()
	{
		if (m_dirtyModules != null && m_dirtyModules.Count > 0)
		{
			foreach (KeyValuePair<int, List<SubModuleParam>> state in states)
			{
				if ((state.Key & curState) == 0)
				{
					continue;
				}
				foreach (SubModuleParam item in state.Value)
				{
					if (m_dirtyModules.Contains(item.uiName))
					{
						bool flag = m_uiModulesUnlockMgr.IsModuleUnlocked(item.uiName);
						UIModuleOptions moduleOptions = m_uiModulesUnlockMgr.GetModuleOptions(item.uiName);
						moduleOptions = ((moduleOptions == null) ? item.uiOptions : moduleOptions);
						if (flag)
						{
							OpenSubModule(item.uiName, item.uiType, item.uiParent, moduleOptions);
						}
						else
						{
							CloseSubModule(item.uiName, isDestroyImm);
						}
					}
				}
			}
			m_dirtyModules.Clear();
			return true;
		}
		return false;
	}

	private void RunBevOpen(UIModule module, bool doTransition = false)
	{
		EUIStatus eUIStatus = status;
		if (eUIStatus != EUIStatus.PreOpen && eUIStatus != EUIStatus.Opened && eUIStatus != EUIStatus.Showed && eUIStatus != EUIStatus.Hide)
		{
			return;
		}
		UIEntityRegistry.RunBevSystem(module, EUIStatus.PreOpen);
		if (doTransition)
		{
			UIEntityRegistry.RunTransitionSystem(module, EUITransitionType.Open);
		}
		if (status == EUIStatus.PreOpen)
		{
			return;
		}
		UIEntityRegistry.RunBevSystem(module, EUIStatus.Opened);
		if (status != EUIStatus.Hide)
		{
			if (doTransition)
			{
				UIEntityRegistry.RunTransitionSystem(module, EUITransitionType.Show);
			}
			if (status != EUIStatus.Opened)
			{
				UIEntityRegistry.RunBevSystem(module, EUIStatus.Showed);
			}
		}
	}

	private void RunBevClose(UIModule module, bool doTransition = false)
	{
		switch (status)
		{
		default:
			return;
		case EUIStatus.Showed:
			if (doTransition)
			{
				UIEntityRegistry.RunTransitionSystem(module, EUITransitionType.Hide);
			}
			UIEntityRegistry.RunBevSystem(module, EUIStatus.Hide);
			goto case EUIStatus.Opened;
		case EUIStatus.Opened:
		case EUIStatus.Hide:
			if (doTransition)
			{
				UIEntityRegistry.RunTransitionSystem(module, EUITransitionType.Close);
			}
			break;
		case EUIStatus.PreOpen:
			break;
		case EUIStatus.Closed:
			return;
		}
		UIEntityRegistry.RunBevSystem(module, EUIStatus.Closed);
	}
}
