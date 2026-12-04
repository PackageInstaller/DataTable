using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimModule : Singleton<UniAnimModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public UniAnimModule _003C_003E4__this;

		public int cid;

		public int formId;

		public int skinId;

		public Transform parent;

		public string layerName;

		public int orderLayer;

		public bool isInteractive;

		private int _003CnGuid_003E5__2;

		private bool _003CbLoaded_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UniAnimModule uniAnimModule = _003C_003E4__this;
			int result;
			try
			{
				if (num == 0)
				{
					goto IL_0255;
				}
				UniAnim value2;
				UniTask<bool> uniTask = default;
				if (uniAnimModule._isDisposing)
				{
					result = 0;
				}
				else
				{
					if (!uniAnimModule._initialized)
					{
						uniAnimModule.Initialize();
					}
					CfgUniAnimResource cfgUniAnimResource = TableCenter.uniAnimResource.Get(cid);
					if (formId == 0 && TableCenter.uniAnimForm.resourceIdMap.TryGetValue(cid, out var value))
					{
						for (int i = 0; i < value.Count; i++)
						{
							if (TableCenter.uniAnimForm.Get(value.get_Item(i)).IsDefault == 1)
							{
								formId = value.get_Item(i);
								break;
							}
						}
					}
					string resourceName = cfgUniAnimResource.Resource;
					if (formId > 0)
					{
						CfgUniAnimForm cfgUniAnimForm = TableCenter.uniAnimForm.Get(formId);
						if (cfgUniAnimForm == null)
						{
							LogGame.LogError($"UniAnim形态配置不存在, 降级使用resource资源 cid={cid}, skinId={skinId}, formId={formId}, resource={cfgUniAnimResource.Resource}");
							formId = 0;
						}
						else if (!string.IsNullOrEmpty(cfgUniAnimForm.Prefab))
						{
							resourceName = cfgUniAnimForm.Prefab;
						}
					}
					value2 = null;
					UniAnimInitParam initParam = new UniAnimInitParam
					{
						cid = cid,
						skinId = skinId,
						guid = uniAnimModule._mapID++,
						parent = parent,
						layerName = layerName,
						orderLayer = orderLayer,
						resourceName = resourceName,
						isInteractive = isInteractive,
						formId = formId
					};
					uniTask = UniTask.FromResult(value: false);
					switch ((UniAnimType)cfgUniAnimResource.ResType)
					{
					case UniAnimType.Live2D:
						(value2, uniTask) = uniAnimModule._live2DManager.CreateAsync(initParam);
						break;
					case UniAnimType.Spine:
						(value2, uniTask) = uniAnimModule._spineManager.CreateAsync(initParam);
						break;
					}
					if (value2 != null && value2.guid != 0)
					{
						_003CnGuid_003E5__2 = value2.guid;
						uniAnimModule._dict.Add(value2.guid, value2);
						_003CbLoaded_003E5__3 = false;
						goto IL_0255;
					}
					result = 0;
				}
				goto end_IL_000e;
				IL_0255:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uniTask.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result2 = awaiter.GetResult();
					_003CbLoaded_003E5__3 = result2;
				}
				finally
				{
					if (num < 0 && !_003CbLoaded_003E5__3)
					{
						uniAnimModule.RemoveItemNow(_003CnGuid_003E5__2);
					}
				}
				if (!_003CbLoaded_003E5__3)
				{
					result = 0;
				}
				else if (!uniAnimModule._dict.TryGetValue(_003CnGuid_003E5__2, out value2))
				{
					result = 0;
				}
				else
				{
					if (isInteractive)
					{
						uniAnimModule._interactive.Add(value2);
						uniAnimModule.HoldInteractiveBgInScreen();
					}
					result = value2.guid;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public UniAnimModule _003C_003E4__this;

		public Transform parent;

		public string layerName;

		public int orderLayer;

		public string name;

		public bool isInteractive;

		public UniAnimType type;

		private int _003CnGuid_003E5__2;

		private bool _003CbLoaded_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UniAnimModule uniAnimModule = _003C_003E4__this;
			int result;
			try
			{
				if (num == 0)
				{
					goto IL_0137;
				}
				UniAnim value;
				UniTask<bool> uniTask = default;
				if (uniAnimModule._isDisposing)
				{
					result = 0;
				}
				else
				{
					if (!uniAnimModule._initialized)
					{
						uniAnimModule.Initialize();
					}
					value = null;
					UniAnimInitParam initParam = new UniAnimInitParam
					{
						cid = 0,
						skinId = 0,
						guid = uniAnimModule._mapID++,
						parent = parent,
						layerName = layerName,
						orderLayer = orderLayer,
						resourceName = name,
						isInteractive = isInteractive
					};
					uniTask = UniTask.FromResult(value: false);
					switch (type)
					{
					case UniAnimType.Live2D:
						(value, uniTask) = uniAnimModule._live2DManager.CreateAsync(initParam);
						break;
					case UniAnimType.Spine:
						(value, uniTask) = uniAnimModule._spineManager.CreateAsync(initParam);
						break;
					}
					if (value != null && value.guid != 0)
					{
						_003CnGuid_003E5__2 = value.guid;
						uniAnimModule._dict.Add(_003CnGuid_003E5__2, value);
						_003CbLoaded_003E5__3 = false;
						goto IL_0137;
					}
					result = 0;
				}
				goto end_IL_000e;
				IL_0137:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uniTask.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result2 = awaiter.GetResult();
					_003CbLoaded_003E5__3 = result2;
				}
				finally
				{
					if (num < 0 && !_003CbLoaded_003E5__3)
					{
						uniAnimModule.RemoveItemNow(_003CnGuid_003E5__2);
					}
				}
				if (!_003CbLoaded_003E5__3)
				{
					result = 0;
				}
				else if (!uniAnimModule._dict.TryGetValue(_003CnGuid_003E5__2, out value))
				{
					result = 0;
				}
				else
				{
					if (isInteractive)
					{
						uniAnimModule._interactive.Add(value);
						uniAnimModule.HoldInteractiveBgInScreen();
					}
					result = value.guid;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private bool _initialized;

	private bool _isDisposing;

	private int _mapID = 1;

	private readonly Dictionary<int, UniAnim> _dict = new Dictionary<int, UniAnim>();

	private readonly List<UniAnim> _interactive = new List<UniAnim>();

	private readonly List<int> _remove = new List<int>();

	private float _emptyTime;

	public Dictionary<long, Dictionary<int, List<(int, int)>>> actionCache = new Dictionary<long, Dictionary<int, List<(int, int)>>>();

	private readonly Live2DManager _live2DManager = new Live2DManager();

	private readonly SpineManager _spineManager = new SpineManager();

	private bool _isDragging;

	private const float LongTouchThreshold = 0.5f;

	private int _touchStartFingerId = int.MinValue;

	private UniAnim _touchStartTarget;

	private readonly List<int> _touchStartActionTags = new List<int>();

	public static bool isEditorMode => false;

	private UniAnimModule()
	{
	}

	private void Initialize()
	{
		_live2DManager.Initialize();
		_spineManager.Initialize();
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		LeanTouch.OnFingerDown += OnTouchStart;
		LeanTouch.OnFingerUp += OnTouchEnd;
		LeanTouch.OnGesture += OnTouch;
		PCInputManager.OnMouseScroll += OnTryMouseScroll;
		_emptyTime = 0f;
		_initialized = true;
	}

	public void Dispose()
	{
		if (_isDisposing)
		{
			return;
		}
		_isDisposing = true;
		try
		{
			RemoveAll();
			_live2DManager.Dispose();
			_spineManager.Dispose();
		}
		finally
		{
			_initialized = false;
			ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
			LeanTouch.OnFingerDown -= OnTouchStart;
			LeanTouch.OnFingerUp -= OnTouchEnd;
			LeanTouch.OnGesture -= OnTouch;
			PCInputManager.OnMouseScroll -= OnTryMouseScroll;
			actionCache.Clear();
			ClearTouchStartState();
			_isDisposing = false;
		}
	}

	public void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_isDisposing)
		{
			return;
		}
		List<KeyValuePair<int, UniAnim>> list = ListPool<KeyValuePair<int, UniAnim>>.Get();
		try
		{
			list.AddRange(_dict);
			foreach (KeyValuePair<int, UniAnim> item in list)
			{
				if (_dict.TryGetValue(item.Key, out var value) && value == item.Value && value.guid == item.Key)
				{
					value.Update(deltaTime, unscaledDeltaTime);
				}
			}
		}
		finally
		{
			ListPool<KeyValuePair<int, UniAnim>>.Put(list);
		}
		if (!_initialized)
		{
			return;
		}
		if (_dict.Count <= 0)
		{
			_emptyTime += deltaTime;
			if (_emptyTime > 10f)
			{
				Dispose();
				return;
			}
		}
		if (_remove.Count == 0)
		{
			return;
		}
		List<int> list2 = ListPool<int>.Get();
		try
		{
			list2.AddRange(_remove);
			_remove.Clear();
			for (int num = list2.Count - 1; num >= 0; num--)
			{
				try
				{
					RemoveItemNow(list2.get_Item(num));
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
				}
			}
		}
		finally
		{
			ListPool<int>.Put(list2);
		}
	}

	private void OnTouchStart(LeanFinger finger)
	{
		ClearTouchStartState();
		List<RaycastResult> list = LeanTouch.RaycastGui(finger.ScreenPosition);
		if (list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _interactive.Count; i++)
		{
			UniAnim uniAnim = _interactive.get_Item(i);
			_touchStartActionTags.Clear();
			if (uniAnim.TryResolveTouchStartAction(list, _touchStartActionTags))
			{
				_touchStartFingerId = finger.Index;
				_touchStartTarget = uniAnim;
				return;
			}
		}
		_touchStartActionTags.Clear();
	}

	private void OnTouchEnd(LeanFinger finger)
	{
		bool flag = IsTouchStartFinger(finger);
		if (finger.Age >= 0.5f)
		{
			if (flag)
			{
				if (_touchStartTarget != null && _touchStartActionTags.Count > 0)
				{
					_touchStartTarget.TryLongTouchByTouchTags(_touchStartActionTags);
				}
				ClearTouchStartState();
			}
		}
		else
		{
			DispatchTouchClick(finger);
			if (flag)
			{
				ClearTouchStartState();
			}
		}
	}

	private void DispatchTouchClick(LeanFinger finger)
	{
		if (IsTouchStartFinger(finger) && _touchStartTarget != null && _touchStartActionTags.Count > 0)
		{
			_touchStartTarget.TryTouch(_touchStartActionTags);
		}
	}

	private bool IsTouchStartFinger(LeanFinger finger)
	{
		if (finger != null)
		{
			return _touchStartFingerId == finger.Index;
		}
		return false;
	}

	private void ClearTouchStartState()
	{
		_touchStartFingerId = int.MinValue;
		_touchStartTarget = null;
		_touchStartActionTags.Clear();
	}

	private void OnTouch(List<LeanFinger> fingers)
	{
		if (fingers.Count != 0 && (OnTryPinchScale(fingers) || OnTryDrag(fingers)))
		{
			HoldInteractiveBgInScreen();
		}
	}

	public int Create(int cid, int skinId, Transform parent, string layerName, int orderLayer, bool isInteractive = true, int formId = 0)
	{
		if (_isDisposing)
		{
			return 0;
		}
		if (!_initialized)
		{
			Initialize();
		}
		CfgUniAnimResource cfgUniAnimResource = TableCenter.uniAnimResource.Get(cid);
		if (formId == 0 && TableCenter.uniAnimForm.resourceIdMap.TryGetValue(cid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (TableCenter.uniAnimForm.Get(value.get_Item(i)).IsDefault == 1)
				{
					formId = value.get_Item(i);
					break;
				}
			}
		}
		string resourceName = cfgUniAnimResource.Resource;
		if (formId > 0)
		{
			CfgUniAnimForm cfgUniAnimForm = TableCenter.uniAnimForm.Get(formId);
			if (cfgUniAnimForm == null)
			{
				LogGame.LogError($"UniAnim形态配置不存在, 降级使用resource资源 cid={cid}, skinId={skinId}, formId={formId}, resource={cfgUniAnimResource.Resource}");
				formId = 0;
			}
			else if (!string.IsNullOrEmpty(cfgUniAnimForm.Prefab))
			{
				resourceName = cfgUniAnimForm.Prefab;
			}
		}
		UniAnim uniAnim = null;
		UniAnimInitParam initParam = new UniAnimInitParam
		{
			cid = cid,
			skinId = skinId,
			guid = _mapID++,
			parent = parent,
			layerName = layerName,
			orderLayer = orderLayer,
			resourceName = resourceName,
			isInteractive = isInteractive,
			formId = formId
		};
		switch ((UniAnimType)cfgUniAnimResource.ResType)
		{
		case UniAnimType.Live2D:
			uniAnim = _live2DManager.Create(initParam);
			break;
		case UniAnimType.Spine:
			uniAnim = _spineManager.Create(initParam);
			break;
		}
		if (uniAnim == null || uniAnim.guid == 0)
		{
			return 0;
		}
		_dict.Add(uniAnim.guid, uniAnim);
		if (isInteractive)
		{
			_interactive.Add(uniAnim);
			HoldInteractiveBgInScreen();
		}
		return uniAnim.guid;
	}

	[AsyncStateMachine(typeof(_003CCreateAsync_003Ed__28))]
	public UniTask<int> CreateAsync(int cid, int skinId, Transform parent, string layerName, int orderLayer, bool isInteractive = true, int formId = 0)
	{
		_003CCreateAsync_003Ed__28 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cid = cid;
		stateMachine.skinId = skinId;
		stateMachine.parent = parent;
		stateMachine.layerName = layerName;
		stateMachine.orderLayer = orderLayer;
		stateMachine.isInteractive = isInteractive;
		stateMachine.formId = formId;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public int Create(UniAnimType type, string name, Transform parent, string layerName, int orderLayer, bool isInteractive = true)
	{
		if (_isDisposing)
		{
			return 0;
		}
		if (!_initialized)
		{
			Initialize();
		}
		UniAnim uniAnim = null;
		UniAnimInitParam initParam = new UniAnimInitParam
		{
			cid = 0,
			skinId = 0,
			guid = _mapID++,
			parent = parent,
			layerName = layerName,
			orderLayer = orderLayer,
			resourceName = name,
			isInteractive = isInteractive
		};
		switch (type)
		{
		case UniAnimType.Live2D:
			uniAnim = _live2DManager.Create(initParam);
			break;
		case UniAnimType.Spine:
			uniAnim = _spineManager.Create(initParam);
			break;
		}
		if (uniAnim == null || uniAnim.guid == 0)
		{
			return 0;
		}
		_dict.Add(uniAnim.guid, uniAnim);
		if (isInteractive)
		{
			_interactive.Add(uniAnim);
			HoldInteractiveBgInScreen();
		}
		return uniAnim.guid;
	}

	[AsyncStateMachine(typeof(_003CCreateAsync_003Ed__30))]
	public UniTask<int> CreateAsync(UniAnimType type, string name, Transform parent, string layerName, int orderLayer, bool isInteractive = true)
	{
		_003CCreateAsync_003Ed__30 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.type = type;
		stateMachine.name = name;
		stateMachine.parent = parent;
		stateMachine.layerName = layerName;
		stateMachine.orderLayer = orderLayer;
		stateMachine.isInteractive = isInteractive;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public UniAnim Get(int id)
	{
		if (_initialized && _dict.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public T Get<T>(int id) where T : UniAnim
	{
		return Get(id) as T;
	}

	public void Remove(int id)
	{
		Get(id)?.GameObjectToPool();
		_remove.Add(id);
	}

	private bool RemoveItemNow(int id)
	{
		if (_dict.TryGetValue(id, out var value))
		{
			if (_touchStartTarget == value)
			{
				ClearTouchStartState();
			}
			_dict.Remove(id);
			_interactive.Remove(value);
			value.Free();
			if (_dict.Count == 0)
			{
				_emptyTime = 0f;
			}
			return true;
		}
		return false;
	}

	private void RemoveAll()
	{
		ClearTouchStartState();
		Dictionary<int, UniAnim> dictionary = new Dictionary<int, UniAnim>(_dict);
		_dict.Clear();
		foreach (KeyValuePair<int, UniAnim> item in dictionary)
		{
			item.Value.Resume();
			item.Value.Free();
		}
		_remove.Clear();
		_interactive.Clear();
	}

	private void OnTryMouseScroll(Vector2 mousePosition, float delta)
	{
		for (int i = 0; i < _interactive.Count; i++)
		{
			_interactive.get_Item(i).TryScale(mousePosition, _interactive.get_Item(i).scale + delta);
		}
	}

	private bool OnTryPinchScale(List<LeanFinger> fingers)
	{
		if (fingers.Count < 2)
		{
			return false;
		}
		Vector2 screenCenter = LeanGesture.GetScreenCenter(fingers);
		Vector2 lastScreenCenter = LeanGesture.GetLastScreenCenter(fingers);
		float scale = 1f;
		LeanGesture.TryGetPinchScale(fingers, screenCenter, lastScreenCenter, ref scale);
		if (!Mathf.Approximately(scale, 1f))
		{
			bool flag = false;
			for (int i = 0; i < _interactive.Count; i++)
			{
				flag |= _interactive.get_Item(i).TryScale(screenCenter, _interactive.get_Item(i).scale + scale - 1f);
			}
			return flag;
		}
		return false;
	}

	protected virtual bool OnTryDrag(List<LeanFinger> fingers)
	{
		Vector2 screenDelta = LeanGesture.GetScreenDelta(fingers);
		Vector2 screenCenter = LeanGesture.GetScreenCenter(fingers);
		if (screenDelta != Vector2.zero)
		{
			bool flag = false;
			for (int i = 0; i < _interactive.Count; i++)
			{
				flag |= _interactive.get_Item(i).TryDrag(screenDelta, screenCenter);
			}
			return flag;
		}
		return false;
	}

	private static long MakeActionCacheKey(int skinId, int formId)
	{
		return ((long)skinId << 32) | (uint)formId;
	}

	public Dictionary<int, List<(int, int)>> GetActionMap(int skinId, int formId)
	{
		long key = MakeActionCacheKey(skinId, formId);
		if (actionCache.TryGetValue(key, out var value))
		{
			return value;
		}
		value = new Dictionary<int, List<(int, int)>>();
		actionCache.set_Item(key, value);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinId);
		if (cfgSkin.IsGeneral && TableCenter.uniAnimAction.soulIdMap.TryGetValue(cfgSkin.SoulId, out var value2))
		{
			foreach (int item in value2)
			{
				CfgUniAnimAction cfgUniAnimAction = TableCenter.uniAnimAction.Get(item);
				if (cfgUniAnimAction.Form == 0 || cfgUniAnimAction.Form == formId)
				{
					AddActionToMap(value, item, cfgUniAnimAction);
				}
			}
		}
		if (TableCenter.uniAnimAction.skinIdMap.TryGetValue(skinId, out var value3))
		{
			foreach (int item2 in value3)
			{
				CfgUniAnimAction cfgUniAnimAction2 = TableCenter.uniAnimAction.Get(item2);
				if (cfgUniAnimAction2.Form == 0 || cfgUniAnimAction2.Form == formId)
				{
					AddActionToMap(value, item2, cfgUniAnimAction2);
				}
			}
		}
		if (formId != 0 && TableCenter.uniAnimAction.formIdMap.TryGetValue(formId, out var value4))
		{
			foreach (int item3 in value4)
			{
				CfgUniAnimAction rConfig = TableCenter.uniAnimAction.Get(item3);
				AddActionToMap(value, item3, rConfig);
			}
		}
		return value;
	}

	private static void AddActionToMap(Dictionary<int, List<(int, int)>> rMap, int nActionId, CfgUniAnimAction rConfig)
	{
		for (int i = 0; i < rConfig.Tag.Count; i++)
		{
			int key = rConfig.Tag.get_Item(i);
			if (!rMap.TryGetValue(key, out var value))
			{
				value = new List<(int, int)>();
				rMap.set_Item(key, value);
			}
			value.Add((nActionId, rConfig.Weight));
		}
	}

	public void HoldInteractiveBgInScreen()
	{
		for (int i = 0; i < _interactive.Count; i++)
		{
			_interactive.get_Item(i).HoldInScreenByPos();
		}
	}
}
