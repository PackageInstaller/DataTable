using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Perf;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LDynamicModule", 10)]
public class LDynamicModule : MonoBehaviour, IUnbindable
{
	public struct Module : IDisposable
	{
		public string name { get; private set; }

		public bool active { get; private set; }

		public GameObject go { get; private set; }

		public LBlendDefinition blend { get; private set; }

		public UIBinding uiBinding { get; private set; }

		public uint instanceId { get; private set; }

		public Module(string name, GameObject go, uint instanceId)
		{
			this.name = name;
			this.go = go;
			blend = go.GetComponent<LBlendDefinition>();
			uiBinding = go.GetComponent<UIBinding>();
			active = false;
			this.instanceId = instanceId;
		}

		public bool IsValid()
		{
			if (!string.IsNullOrEmpty(name))
			{
				return go != null;
			}
			return false;
		}

		public void SetActive(bool v)
		{
			if (active == v)
			{
				return;
			}
			active = v;
			if (!go)
			{
				return;
			}
			if (active)
			{
				blend?.CompleteAll();
				if (!go.activeSelf)
				{
					go.SetActive(value: true);
				}
				if ((bool)blend)
				{
					blend.OpenReset();
					blend.PlayOpen(null);
				}
				return;
			}
			blend?.CompleteAll();
			if (!go.activeSelf)
			{
				return;
			}
			if ((bool)blend)
			{
				blend.CloseReset();
				GameObject thizGo = go;
				blend.PlayClose(() =>
				{
					if ((bool)thizGo)
					{
						thizGo.SetActive(value: false);
					}
				});
			}
			else
			{
				go.SetActive(value: false);
			}
		}

		public void Dispose()
		{
			if (PrefabManager.Instance != null)
			{
				PrefabManager.Instance.RecycleByLoader(go);
			}
		}
	}

	private struct RegisteredModule
	{
		public UIEntity parent;

		public string moduleName;

		public UIModule module;

		public Type moduleType;
	}

	public readonly struct ToggleModuleDef(string moduleName, string assetName)
	{
		public readonly string moduleName = moduleName;

		public readonly string assetName = assetName;
	}

	public bool lowDeviceUseUnload = true;

	public bool forceUseUnload;

	public bool isTileChildeNode = true;

	public bool needRebindAnimator = true;

	public static bool FORCE_USE_UNLOAD;

	public const string ModuleNameNull = "";

	private readonly Dictionary<string, RegisteredModule> _registeredModules = new Dictionary<string, RegisteredModule>();

	private readonly Dictionary<string, Action<object>> _registerCallbacks = new Dictionary<string, Action<object>>();

	private string oldModuleName = "";

	private string _desiredModuleName = "";

	public readonly Dictionary<string, Module> Modules = new Dictionary<string, Module>();

	private readonly Dictionary<string, ToggleModuleDef> _toggleModuleDefs = new Dictionary<string, ToggleModuleDef>();

	private Dictionary<uint, string> _asyncLoadModules = new Dictionary<uint, string>();

	private Dictionary<uint, bool> _asyncLoadAutoHideOthers = new Dictionary<uint, bool>();

	private bool _pendingAutoHideOthersOnInstantiate = true;

	private float _hideOldModuleDelay;

	private Coroutine _hideCoroutine;

	private Module _modulePendingHide;

	private Action _presentationCallback;

	private UIModule _presentationModule;

	private int _presentationActiveFrame = -1;

	private uint _presentationVersion;

	public UnityAction<string> onActivateModule;

	public LuaTable luaTable { get; private set; }

	public string currentModuleName { get; private set; } = "";

	public bool UseUnload
	{
		get
		{
			if (!MemoryCachePolicy.autoUnloadDynamic)
			{
				if (!forceUseUnload)
				{
					return FORCE_USE_UNLOAD;
				}
				return true;
			}
			if ((!DeviceGradeHelper.IsLowMemoryDevice() && AppConfigManager.IsPcPlatformForUI) || (!lowDeviceUseUnload && !FORCE_USE_UNLOAD))
			{
				return forceUseUnload;
			}
			return true;
		}
	}

	public float HideOldModuleDelay
	{
		get
		{
			return _hideOldModuleDelay;
		}
		private set
		{
			_hideOldModuleDelay = value;
		}
	}

	private void OnDestroy()
	{
		ClearBindings();
	}

	public void SetLuaTable(LuaTable t)
	{
		luaTable = t;
	}

	public void AddToggleModuleDef(string key, string assetName)
	{
		AddToggleModuleDef(key, key, assetName);
	}

	private void AddToggleModuleDef(string key, string moduleName, string assetName)
	{
		if (string.IsNullOrEmpty(key))
		{
			MJLog.LogError("AddToggleModuleDef failed: key is null/empty.");
		}
		else if (string.IsNullOrEmpty(moduleName))
		{
			MJLog.LogError("AddToggleModuleDef failed: moduleName is null/empty. key:{0}", key);
		}
		else if (string.IsNullOrEmpty(assetName))
		{
			MJLog.LogError("AddToggleModuleDef failed: assetName is null/empty. key:{0}, moduleName:{1}", key, moduleName);
		}
		else
		{
			_toggleModuleDefs.set_Item(key, new ToggleModuleDef(moduleName, assetName));
		}
	}

	public Module GetModule(string moduleName)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			return default;
		}
		Modules.TryGetValue(moduleName, out var value);
		return value;
	}

	public Module GetCurrentModule()
	{
		return GetModule(currentModuleName);
	}

	public bool HasModule(string moduleName)
	{
		return Modules.ContainsKey(moduleName);
	}

	private void InternalSetModuleActive(Module module, bool active)
	{
		if (module.IsValid())
		{
			module.SetActive(active);
			Modules.set_Item(module.name, module);
		}
	}

	private void DeactivateCurrentModule()
	{
		Module currentModule = GetCurrentModule();
		if (currentModule.IsValid())
		{
			InternalSetModuleActive(currentModule, active: false);
			LuaFunction luaFunction = luaTable?.Get<LuaFunction>("itemBind");
			if (luaFunction != null)
			{
				luaFunction.Action<LuaTable, string, string, UIBinding>(luaTable, currentModuleName, null, null);
				luaFunction.Dispose();
			}
			CheckUnloadModule(currentModule);
		}
		currentModuleName = "";
	}

	private bool IsSupersededByNewerRequest(string moduleName)
	{
		return _desiredModuleName != moduleName;
	}

	private void InstantiateAsyncComplete(uint uid, GameObject go)
	{
		if (go == null || this == null || gameObject == null)
		{
			_asyncLoadModules.Remove(uid);
			_asyncLoadAutoHideOthers.Remove(uid);
			if (go != null && PrefabManager.Instance != null)
			{
				PrefabManager.Instance.RecycleByLoader(go);
			}
			return;
		}
		uint instanceId = go.GetComponent<PrefabInstance>().instanceId;
		go.transform.localPosition = Vector3.zero;
		go.transform.rotation = transform.rotation;
		RectTransform rectTransform = go.transform as RectTransform;
		if ((bool)rectTransform)
		{
			rectTransform.anchoredPosition3D = Vector3.zero;
		}
		if (!_asyncLoadModules.TryGetValue(uid, out var value))
		{
			return;
		}
		_asyncLoadModules.Remove(uid);
		bool autoHideOthers = true;
		if (_asyncLoadAutoHideOthers.TryGetValue(uid, out var value2))
		{
			autoHideOthers = value2;
			_asyncLoadAutoHideOthers.Remove(uid);
		}
		ApplyModuleInstanceDefaults(value, go);
		Module value3 = new Module(value, go, instanceId);
		Modules.Add(value, value3);
		if (IsSupersededByNewerRequest(value))
		{
			if (value3.go.activeSelf)
			{
				value3.go.SetActive(value: false);
			}
		}
		else
		{
			ActivateModule(value, autoHideOthers);
		}
	}

	private void InstantiateComplete(string moduleName, GameObject go)
	{
		uint instanceId = go.GetComponent<PrefabInstance>().instanceId;
		go.transform.localPosition = Vector3.zero;
		go.transform.rotation = transform.rotation;
		RectTransform rectTransform = go.transform as RectTransform;
		if ((bool)rectTransform)
		{
			rectTransform.anchoredPosition3D = Vector3.zero;
		}
		ApplyModuleInstanceDefaults(moduleName, go);
		Module value = new Module(moduleName, go, instanceId);
		Modules.Add(moduleName, value);
		bool pendingAutoHideOthersOnInstantiate = _pendingAutoHideOthersOnInstantiate;
		_pendingAutoHideOthersOnInstantiate = true;
		ActivateModule(moduleName, pendingAutoHideOthersOnInstantiate);
	}

	private void ApplyModuleInstanceDefaults(string moduleName, GameObject go)
	{
		if (!go)
		{
			return;
		}
		go.name = moduleName;
		if (needRebindAnimator)
		{
			Animator animator = FindNearestAnimator(go.transform);
			if ((bool)animator)
			{
				animator.Rebind();
			}
		}
	}

	private void ActivateModule(string moduleName, bool autoHideOthers = true)
	{
		Module module = GetModule(moduleName);
		if (!module.IsValid())
		{
			Debug.LogError("Module '" + moduleName + "' is not valid.");
			return;
		}
		if (currentModuleName != moduleName)
		{
			string text = currentModuleName;
			Module module2 = GetModule(text);
			if (autoHideOthers && module2.IsValid())
			{
				if (_hideOldModuleDelay > 0f)
				{
					_modulePendingHide = module2;
					_hideCoroutine = StartCoroutine(HideModuleAfterDelay(module2));
				}
				else
				{
					InternalSetModuleActive(module2, active: false);
					CheckUnloadModule(module2);
				}
			}
			if (isTileChildeNode && transform.parent != null)
			{
				AmendmentChildParent(module.go.transform, transform);
			}
			else
			{
				module.go.transform.SetAsLastSibling();
			}
			oldModuleName = currentModuleName;
			currentModuleName = moduleName;
			InternalSetModuleActive(module, active: true);
			LuaFunction luaFunction = luaTable?.Get<LuaFunction>("itemBind");
			if (luaFunction != null)
			{
				if (HideOldModuleDelay > 0f || !autoHideOthers)
				{
					luaFunction.Action(luaTable, "Nono", moduleName, module.uiBinding);
				}
				else
				{
					luaFunction.Action(luaTable, text, moduleName, module.uiBinding);
				}
				luaFunction.Dispose();
			}
			if (_registeredModules.TryGetValue(moduleName, out var value))
			{
				UIEntityRegistry.RunBevSystem(value.module, EUIStatus.Showed);
			}
		}
		else
		{
			InternalSetModuleActive(module, active: true);
		}
		onActivateModule?.Invoke(moduleName);
	}

	private Animator FindNearestAnimator(Transform t)
	{
		Transform parent = t.parent;
		while (parent != null)
		{
			Animator component = parent.GetComponent<Animator>();
			if (component != null)
			{
				return component;
			}
			parent = parent.parent;
		}
		return null;
	}

	private bool ResolveAutoHideOthersFromLuaSubConfig(string moduleKey, bool fromCaller)
	{
		if (this.luaTable == null || string.IsNullOrEmpty(moduleKey) || !this.luaTable.ContainsKey(moduleKey))
		{
			return fromCaller;
		}
		LuaTable luaTable = null;
		try
		{
			luaTable = this.luaTable.Get<LuaTable>(moduleKey);
			if (luaTable == null || !luaTable.ContainsKey("autoHideOthers"))
			{
				return fromCaller;
			}
			return luaTable.Get<bool>("autoHideOthers");
		}
		finally
		{
			luaTable?.Dispose();
		}
	}

	public void SetCurrentModule(string moduleName, string assetName = null, bool autoHideOthers = true)
	{
		CancelPresentationCallback();
		SetCurrentModuleInternal(moduleName, assetName, autoHideOthers);
	}

	private void SetCurrentModuleInternal(string moduleName, string assetName, bool autoHideOthers)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			_desiredModuleName = "";
			DeactivateCurrentModule();
			return;
		}
		_desiredModuleName = moduleName;
		if (moduleName == currentModuleName)
		{
			return;
		}
		autoHideOthers = ResolveAutoHideOthersFromLuaSubConfig(moduleName, autoHideOthers);
		ForceCompletePendingHide();
		if (HasModule(moduleName))
		{
			ActivateModule(moduleName, autoHideOthers);
			return;
		}
		string text = null;
		if (!string.IsNullOrEmpty(assetName))
		{
			text = assetName;
		}
		else
		{
			LuaFunction luaFunction = luaTable?.Get<LuaFunction>("itemAssetName");
			if (luaFunction != null)
			{
				text = luaFunction.Func<LuaTable, string, string>(luaTable, moduleName);
				luaFunction.Dispose();
				if (!string.IsNullOrEmpty(text))
				{
					text += ".prefab";
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError("Failed to get module asset load key. moduleName:" + moduleName);
			return;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		Transform parent = transform;
		if (isTileChildeNode && transform.parent != null)
		{
			parent = transform.parent;
		}
		if (luaTable != null && luaTable.ContainsKey("isAsync"))
		{
			foreach (KeyValuePair<uint, string> asyncLoadModule in _asyncLoadModules)
			{
				if (asyncLoadModule.Value == moduleName)
				{
					return;
				}
			}
			uint key = UIManager.uiLoader.SpawnAsync(text, (uint uid, GameObject go) =>
			{
				InstantiateAsyncComplete(uid, go);
				if (go != null && this != null && base.gameObject != null && isTileChildeNode && transform.parent != null)
				{
					AmendmentChildParent(go.transform, transform);
				}
			}, parent, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
			_asyncLoadModules.set_Item(key, moduleName);
			_asyncLoadAutoHideOthers.set_Item(key, autoHideOthers);
		}
		else
		{
			_pendingAutoHideOthersOnInstantiate = autoHideOthers;
			GameObject gameObject = UIManager.uiLoader.Spawn(text, parent, defaultActive: true, EAssetOperationModule.UI);
			InstantiateComplete(moduleName, gameObject);
			if (isTileChildeNode && transform.parent != null)
			{
				AmendmentChildParent(gameObject.transform, transform);
			}
		}
	}

	public void HideNonCurrentModules(bool isAutoHideOthers = true)
	{
		ForceCompletePendingHide();
		string text = currentModuleName;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Module> module in Modules)
		{
			Module value = module.Value;
			if (value.IsValid() && !(value.name == text))
			{
				list.Add(module.Key);
			}
		}
		if (Modules.TryGetValue(text, out var _) && !isAutoHideOthers && text != oldModuleName)
		{
			UnbindModule(oldModuleName, isForce: true);
		}
		foreach (string item in list)
		{
			if (Modules.TryGetValue(item, out var value3))
			{
				InternalSetModuleActive(value3, active: false);
				CheckUnloadModule(value3);
			}
		}
	}

	public void SetCurrentModule<T>(UIEntity parent, string moduleName, string assetName, ELPrefabLoadType loadType = ELPrefabLoadType.ForceSync, Action<T> onReady = null, bool autoHideOthers = true, Action<T> onPresented = null) where T : UIModule, new()
	{
		CancelPresentationCallback();
		uint version = _presentationVersion;
		if (string.IsNullOrEmpty(moduleName))
		{
			SetCurrentModuleInternal(null, assetName, autoHideOthers);
			onReady?.Invoke(null);
			return;
		}
		_desiredModuleName = moduleName;
		if (_registeredModules.TryGetValue(moduleName, out var value) && value.module is T val)
		{
			if (UIEntityRegistry.Contains(value.module))
			{
				SetCurrentModuleInternal(moduleName, assetName, autoHideOthers);
				onReady?.Invoke(val);
				SchedulePresentationCallback(moduleName, val, onPresented, version);
				return;
			}
			_registeredModules.Remove(moduleName);
			_registerCallbacks.Remove(moduleName);
		}
		RegisterModule(parent, moduleName, assetName, loadType, (T module) =>
		{
			if (!IsSupersededByNewerRequest(moduleName))
			{
				if (module != null)
				{
					SetCurrentModuleInternal(moduleName, assetName, autoHideOthers);
				}
				onReady?.Invoke(module);
				SchedulePresentationCallback(moduleName, module, onPresented, version);
			}
		});
	}

	private void SchedulePresentationCallback<T>(string moduleName, T module, Action<T> callback, uint version) where T : UIModule
	{
		if (callback != null && module != null && version == _presentationVersion && !IsSupersededByNewerRequest(moduleName) && !(currentModuleName != moduleName) && UIEntityRegistry.Contains(module))
		{
			_presentationModule = module;
			_presentationCallback = () =>
			{
				callback(module);
			};
			_presentationActiveFrame = -1;
			UpdateSource.AddAfterLateUpdateEventHandler(TryInvokePresentationCallback, "LDynamicModule.onPresented");
		}
	}

	private void CancelPresentationCallback()
	{
		_presentationVersion++;
		if (_presentationCallback != null)
		{
			UpdateSource.RemoveAfterLateUpdateEventHandler(TryInvokePresentationCallback);
		}
		_presentationCallback = null;
		_presentationModule = null;
		_presentationActiveFrame = -1;
	}

	private void TryInvokePresentationCallback()
	{
		Module currentModule = GetCurrentModule();
		if (this == null || _presentationModule == null || !UIEntityRegistry.Contains(_presentationModule) || IsSupersededByNewerRequest(currentModuleName) || !currentModule.IsValid() || !currentModule.active || currentModule.go != _presentationModule.gameObject)
		{
			CancelPresentationCallback();
			return;
		}
		bool flag = currentModule.go.activeInHierarchy;
		bool flag2 = false;
		for (IUIEntity parent = _presentationModule.parent; parent != null; parent = parent.parent)
		{
			bool flag3 = !UIEntityRegistry.Contains(parent);
			if (!flag3)
			{
				bool flag4 = ((parent is IBevSystem { status: var status } && (status == EUIStatus.ReqClose || (uint)(status - 5) <= 1u)) ? true : false);
				flag3 = flag4;
			}
			if (flag3)
			{
				CancelPresentationCallback();
				return;
			}
			if (parent is Page page)
			{
				flag2 |= !page.isShowed;
				flag &= page.isShowed && page.gameObject != null && page.gameObject.activeInHierarchy;
			}
			else if (parent is UIModule uIModule)
			{
				flag &= uIModule.gameObject != null && uIModule.gameObject.activeInHierarchy;
			}
		}
		if (!flag)
		{
			if (!flag2)
			{
				CancelPresentationCallback();
			}
			else
			{
				_presentationActiveFrame = -1;
			}
		}
		else if (_presentationActiveFrame < 0)
		{
			_presentationActiveFrame = Time.frameCount;
		}
		else if (Time.frameCount > _presentationActiveFrame)
		{
			Action presentationCallback = _presentationCallback;
			CancelPresentationCallback();
			presentationCallback?.Invoke();
		}
	}

	public void SetCurrentModuleByKey<T>(UIEntity parent, string key, ELPrefabLoadType loadType = ELPrefabLoadType.ForceSync, Action<T> onReady = null, bool autoHideOthers = true, Action<T> onPresented = null) where T : UIModule, new()
	{
		ToggleModuleDef value;
		if (string.IsNullOrEmpty(key))
		{
			SetCurrentModule(null);
			onReady?.Invoke(null);
		}
		else if (!_toggleModuleDefs.TryGetValue(key, out value))
		{
			CancelPresentationCallback();
			Debug.LogError("SetCurrentModuleByKey failed: key not registered. key:" + key);
			onReady?.Invoke(null);
		}
		else
		{
			SetCurrentModule(parent, value.moduleName, value.assetName, loadType, onReady, autoHideOthers, onPresented);
		}
	}

	private void PreloadModule(string moduleName, string assetName = null, ELPrefabLoadType loadType = ELPrefabLoadType.ForceAsync, Action<bool> onComplete = null)
	{
		if (this == null || base.gameObject == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		if (HasModule(moduleName))
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		string text = assetName;
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError("Failed to get module asset load key. moduleName:" + moduleName);
			onComplete?.Invoke(obj: false);
			return;
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		Transform parent = transform;
		if (isTileChildeNode && transform.parent != null)
		{
			parent = transform.parent;
		}
		if (loadType == ELPrefabLoadType.ForceAsync)
		{
			foreach (KeyValuePair<uint, string> asyncLoadModule in _asyncLoadModules)
			{
				if (asyncLoadModule.Value == moduleName)
				{
					return;
				}
			}
			uint key = UIManager.uiLoader.SpawnAsync(text, (uint uid, GameObject go) =>
			{
				if (go == null || this == null || base.gameObject == null)
				{
					_asyncLoadModules.Remove(uid);
					_asyncLoadAutoHideOthers.Remove(uid);
					if (go != null && PrefabManager.Instance != null)
					{
						PrefabManager.Instance.RecycleByLoader(go);
					}
					onComplete?.Invoke(obj: false);
				}
				else
				{
					InstantiateAsyncComplete(uid, go);
					if (isTileChildeNode && transform.parent != null)
					{
						AmendmentChildParent(go.transform, transform);
					}
					onComplete?.Invoke(obj: true);
				}
			}, parent, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
			_asyncLoadModules.set_Item(key, moduleName);
			_asyncLoadAutoHideOthers.set_Item(key, true);
		}
		else
		{
			GameObject gameObject = UIManager.uiLoader.Spawn(text, parent, defaultActive: true, EAssetOperationModule.UI);
			InstantiateComplete(moduleName, gameObject);
			onComplete?.Invoke(obj: true);
			if (isTileChildeNode)
			{
				AmendmentChildParent(gameObject.transform, transform);
			}
		}
	}

	public void AmendmentChildParent(Transform child, Transform parent)
	{
		int siblingIndex = parent.GetSiblingIndex();
		child.SetSiblingIndex(siblingIndex + 1);
	}

	public void ClearBindings()
	{
		CancelPresentationCallback();
		if (_hideCoroutine != null)
		{
			StopCoroutine(_hideCoroutine);
			_hideCoroutine = null;
		}
		foreach (KeyValuePair<string, RegisteredModule> registeredModule in _registeredModules)
		{
			UnbindModule(registeredModule.Key, isForce: true);
		}
		foreach (KeyValuePair<string, RegisteredModule> registeredModule2 in _registeredModules)
		{
			RegisteredModule value = registeredModule2.Value;
			if (value.module != null && UIEntityRegistry.Contains(value.module))
			{
				UIEntityRegistry.RunBevSystem(value.module, EUIStatus.Closed);
				GameObject gameObject = value.module.gameObject;
				if (!(gameObject != null) || value.parent == null || !value.parent.RemoveModuleMulti(gameObject, value.moduleType))
				{
					UIEntityRegistry.ReleaseAndRemoveEntity(value.module);
				}
			}
		}
		foreach (KeyValuePair<string, Module> module in Modules)
		{
			module.Value.Dispose();
		}
		Modules.Clear();
		currentModuleName = "";
		_desiredModuleName = "";
		_registeredModules.Clear();
		_registerCallbacks.Clear();
		_asyncLoadModules.Clear();
		_asyncLoadAutoHideOthers.Clear();
		_pendingAutoHideOthersOnInstantiate = true;
		luaTable?.Dispose();
		luaTable = null;
	}

	public void SetOldModuleDelay(float delay)
	{
		_hideOldModuleDelay = delay;
	}

	private IEnumerator HideModuleAfterDelay(Module moduleToHide)
	{
		yield return new WaitForSeconds(HideOldModuleDelay);
		if (moduleToHide.IsValid() && moduleToHide.name != currentModuleName)
		{
			InternalSetModuleActive(moduleToHide, active: false);
			CheckUnloadModule(moduleToHide);
			UnbindModule(moduleToHide.name);
		}
		_hideCoroutine = null;
	}

	private void UnbindModule(string moduleName, bool isForce = false)
	{
		if (luaTable == null)
		{
			return;
		}
		LuaFunction luaFunction = luaTable?.Get<LuaFunction>("unBind");
		if (luaFunction != null)
		{
			if ((luaFunction != null && moduleName != currentModuleName) | isForce)
			{
				luaFunction.Action(luaTable, moduleName);
				luaFunction.Dispose();
			}
			else
			{
				luaFunction.Dispose();
			}
		}
	}

	private bool CheckUnloadModule(Module module)
	{
		if (module.IsValid())
		{
			string text = module.name;
			if (_registeredModules.TryGetValue(text, out var value))
			{
				UIEntityRegistry.RunBevSystem(value.module, EUIStatus.Hide);
			}
			bool useUnload = UseUnload;
			if (useUnload)
			{
				UnbindModule(text, isForce: true);
				if (_registeredModules.TryGetValue(text, out var value2))
				{
					UIEntityRegistry.RunBevSystem(value2.module, EUIStatus.Closed);
					value2.parent.RemoveModuleMulti(module.go, value2.moduleType);
				}
				_registeredModules.Remove(text);
				_registerCallbacks.Remove(text);
				module.Dispose();
				Modules.Remove(module.name);
			}
			return useUnload;
		}
		return false;
	}

	private void ForceCompletePendingHide()
	{
		if (_hideCoroutine != null)
		{
			StopCoroutine(_hideCoroutine);
			if (_modulePendingHide.IsValid())
			{
				InternalSetModuleActive(_modulePendingHide, active: false);
				CheckUnloadModule(_modulePendingHide);
				UnbindModule(_modulePendingHide.name);
			}
			_hideCoroutine = null;
		}
	}

	public T GetModuleComponent<T>(string moduleName) where T : Component
	{
		if (!Modules.TryGetValue(moduleName, out var value))
		{
			Debug.LogError("模块" + moduleName + "不存在");
			return null;
		}
		return value.go.GetComponent<T>();
	}

	public UIBinding GetCurrentUIBinding()
	{
		Module currentModule = GetCurrentModule();
		if (!currentModule.IsValid())
		{
			return null;
		}
		return currentModule.uiBinding;
	}

	public bool IsModuleActive(string moduleName)
	{
		Module module = GetModule(moduleName);
		if (module.IsValid())
		{
			return module.active;
		}
		return false;
	}

	public bool IsModuleRegister(string moduleName)
	{
		if (_registeredModules.TryGetValue(moduleName, out var value))
		{
			return UIEntityRegistry.Contains(value.module);
		}
		return false;
	}

	public void RegisterModule<T>(UIEntity parent, string moduleName, string assetName, ELPrefabLoadType loadType = ELPrefabLoadType.ForceSync, Action<T> onRegisterComplete = null) where T : UIModule, new()
	{
		if (_registeredModules.TryGetValue(moduleName, out var value) && value.module is T obj)
		{
			if (UIEntityRegistry.Contains(value.module))
			{
				onRegisterComplete?.Invoke(obj);
				return;
			}
			_registeredModules.Remove(moduleName);
			_registerCallbacks.Remove(moduleName);
		}
		if (onRegisterComplete != null)
		{
			_registerCallbacks.set_Item(moduleName, (Action<object>)((object obj2) =>
			{
				onRegisterComplete(obj2 as T);
			}));
		}
		foreach (KeyValuePair<uint, string> asyncLoadModule in _asyncLoadModules)
		{
			if (asyncLoadModule.Value == moduleName)
			{
				return;
			}
		}
		PreloadModule(moduleName, assetName, loadType, (bool isSuccess) =>
		{
			if (!isSuccess || parent == null || !UIEntityRegistry.Contains(parent))
			{
				Debug.LogError($"模块注册放弃（失败或 parent 已释放）：registerName={moduleName}, isSuccess={isSuccess}");
				NotifyRegisterFailed();
			}
			else
			{
				T val = AddModuleInternal<T>(moduleName, parent);
				if (val == null)
				{
					Debug.LogError("模块绑定失败（未找到UIBinding）：registerName=" + moduleName);
					NotifyRegisterFailed();
				}
				else
				{
					RegisteredModule value2 = new RegisteredModule
					{
						parent = parent,
						moduleName = moduleName,
						module = val,
						moduleType = typeof(T)
					};
					_registeredModules.set_Item(moduleName, value2);
					if (currentModuleName == moduleName)
					{
						UIEntityRegistry.RunBevSystem(val, EUIStatus.Showed);
					}
					if (_registerCallbacks.TryGetValue(moduleName, out var value3))
					{
						value3(val);
						_registerCallbacks.Remove(moduleName);
					}
				}
			}
		});
		void NotifyRegisterFailed()
		{
			if (_registerCallbacks.TryGetValue(moduleName, out var value2))
			{
				_registerCallbacks.Remove(moduleName);
				value2(null);
			}
			else
			{
				onRegisterComplete?.Invoke(null);
			}
		}
	}

	public UIModule GetCurrentUIModule()
	{
		string text = GetCurrentModule().name;
		if (!string.IsNullOrEmpty(text) && _registeredModules.TryGetValue(text, out var value))
		{
			return value.module;
		}
		return null;
	}

	public void SetModuleActive(string moduleName, bool active)
	{
		if (!Modules.TryGetValue(moduleName, out var value))
		{
			Debug.LogError("模块" + moduleName + "不存在");
		}
		else if (value.IsValid())
		{
			SetCurrentModule(moduleName);
		}
	}

	public T GetRegisteredModule<T>(string moduleName) where T : class
	{
		if (_registeredModules.TryGetValue(moduleName, out var value) && (object)value is T result)
		{
			return result;
		}
		return null;
	}

	private T AddModuleInternal<T>(string moduleName, UIEntity parent) where T : UIEntity, new()
	{
		Module module = GetModule(moduleName);
		UIBinding uIBinding = (module.IsValid() ? module.uiBinding : GetCurrentUIBinding());
		if (uIBinding == null)
		{
			Debug.LogError("模块" + moduleName + "未找到UIBinding");
			return null;
		}
		T val = parent.AddModuleMulti<T, GameObject>(parent, uIBinding.gameObject);
		if (val is UIModule uIModule)
		{
			uIModule.BindGamepadComponent();
		}
		return val;
	}
}
