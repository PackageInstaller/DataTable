using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.UI;

public class LoadComponent : UIComponent
{
	internal class LoadAsyncParam : IClass
	{
		public EUIPageHideMode hideMode;

		public bool defaulActive;

		public Vector3 defaulPosition = new Vector3(-100000f, -100000f, 0f);

		public Action<uint, GameObject> onComplete;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			onComplete = null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public LoadComponent _003C_003E4__this;

		public bool isLoaded;

		public GameObject go;

		public Action<uint, GameObject> onComplete;

		internal void _003CSpawnAsyncTask_003Eb__0(uint insId, GameObject ret)
		{
			_003C_003E4__this.m_loadInstanceIds.Remove(insId);
			isLoaded = true;
			go = ret;
			if (go != null)
			{
				onComplete?.Invoke(insId, go);
			}
		}

		internal bool _003CSpawnAsyncTask_003Eb__1()
		{
			return isLoaded;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LoadComponent _003C_003E4__this;

		public string path;

		public Action<uint, GameObject> onComplete;

		public Transform parent;

		public LoadPriority priority;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = loadComponent.SpawnAsyncTask(path, onComplete, parent, defaultActive: true, priority, instantiateAsync: true).GetAwaiter();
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
				result = awaiter.GetResult();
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
	private struct _003CLoadAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LoadComponent _003C_003E4__this;

		public string path;

		public Action<uint, GameObject> onComplete;

		public Transform parent;

		public LoadPriority priority;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = loadComponent.SpawnAsyncTask(path, onComplete, parent, defaultActive: true, priority, instantiateAsync: true).GetAwaiter();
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
				result = awaiter.GetResult();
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
	private struct _003CLoadAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LoadComponent _003C_003E4__this;

		public string path;

		public Transform parent;

		public bool defaulActive;

		public LoadPriority priority;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = loadComponent.LoadAsyncAdvanced(path, parent, defaulActive, priority).GetAwaiter();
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
				result = awaiter.GetResult();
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
	private struct _003CLoadAsyncAdvanced_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LoadComponent _003C_003E4__this;

		public string path;

		public Transform parent;

		public bool defaulActive;

		public LoadPriority priority;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = loadComponent.SpawnAsyncTask(path, null, parent, defaulActive, priority, instantiateAsync: true).GetAwaiter();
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
				result = awaiter.GetResult();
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
	private struct _003CLoadInstantiateAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public bool bSetScaleZero;

		public LoadComponent _003C_003E4__this;

		public string path;

		public Transform parent;

		public bool defaulActive;

		public LoadPriority priority;

		public bool isUI;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				GameObject gameObject;
				if (num != 0)
				{
					if (num != 1)
					{
						gameObject = null;
						if (bSetScaleZero)
						{
							awaiter = loadComponent.SpawnAsyncTask(path, (uint insId, GameObject go) =>
							{
								if (go != null)
								{
									go.transform.localScale = new Vector3(0f, 1f, 1f);
								}
							}, parent, defaulActive, priority, instantiateAsync: true, setOriginAnchoredPosition: true, isUI).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00c2;
						}
						awaiter = loadComponent.SpawnAsyncTask(path, null, parent, defaulActive, priority, instantiateAsync: true, setOriginAnchoredPosition: true, isUI).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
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
					gameObject = awaiter.GetResult();
					goto IL_0150;
				}
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00c2;
				IL_00c2:
				gameObject = awaiter.GetResult();
				goto IL_0150;
				IL_0150:
				result = gameObject;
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
	private struct _003CSpawnAsyncTask_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public LoadComponent _003C_003E4__this;

		public Action<uint, GameObject> onComplete;

		public string path;

		public Transform parent;

		public bool defaultActive;

		public LoadPriority priority;

		public bool instantiateAsync;

		public bool setOriginAnchoredPosition;

		public bool isUI;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoadComponent loadComponent = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass9_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.onComplete = onComplete;
					_003C_003E8__1.isLoaded = false;
					_003C_003E8__1.go = null;
					uint item = UIManager.uiLoader.SpawnAsync(path, (uint insId, GameObject ret) =>
					{
						_003C_003E8__1._003C_003E4__this.m_loadInstanceIds.Remove(insId);
						_003C_003E8__1.isLoaded = true;
						_003C_003E8__1.go = ret;
						if (_003C_003E8__1.go != null)
						{
							_003C_003E8__1.onComplete?.Invoke(insId, _003C_003E8__1.go);
						}
					}, parent, defaultActive, EAssetOperationModule.UI, priority, instantiateAsync, setOriginAnchoredPosition, loadPrefabSync: false, isUI);
					if (!_003C_003E8__1.isLoaded)
					{
						loadComponent.m_loadInstanceIds.Add(item);
					}
					awaiter = UniTask.WaitUntil(() => _003C_003E8__1.isLoaded).GetAwaiter();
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
				awaiter.GetResult();
				result = _003C_003E8__1.go;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private AssetPreloader m_Preloader;

	private HashSet<uint> m_loadInstanceIds = new HashSet<uint>();

	public GameObject Load(string path, Transform parent, bool defaulActive = true)
	{
		GameObject gameObject = UIManager.uiLoader.Spawn(path, parent, defaulActive, EAssetOperationModule.UI);
		if (gameObject == null)
		{
			return null;
		}
		uint instanceId = gameObject.GetComponent<PrefabInstance>().instanceId;
		m_loadInstanceIds.Add(instanceId);
		return gameObject;
	}

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__4))]
	public UniTask<GameObject> LoadAsync(string path, Transform parent, Action<uint, GameObject> onComplete, LoadPriority priority = LoadPriority.Low)
	{
		_003CLoadAsync_003Ed__4 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.onComplete = onComplete;
		stateMachine.priority = priority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__5))]
	public UniTask<GameObject> LoadAsync(string path, Transform parent, Action<uint, GameObject> onComplete, bool defaulActive = true, LoadPriority priority = LoadPriority.Low)
	{
		_003CLoadAsync_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.onComplete = onComplete;
		stateMachine.priority = priority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__6))]
	public UniTask<GameObject> LoadAsync(string path, Transform parent, bool defaulActive = true, LoadPriority priority = LoadPriority.Low)
	{
		_003CLoadAsync_003Ed__6 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.defaulActive = defaulActive;
		stateMachine.priority = priority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAsyncAdvanced_003Ed__7))]
	public UniTask<GameObject> LoadAsyncAdvanced(string path, Transform parent, bool defaulActive = true, LoadPriority priority = LoadPriority.Extra)
	{
		_003CLoadAsyncAdvanced_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.defaulActive = defaulActive;
		stateMachine.priority = priority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadInstantiateAsync_003Ed__8))]
	public UniTask<GameObject> LoadInstantiateAsync(string path, Transform parent, bool defaulActive = true, LoadPriority priority = LoadPriority.Low, bool bSetScaleZero = false, bool isUI = false)
	{
		_003CLoadInstantiateAsync_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.parent = parent;
		stateMachine.defaulActive = defaulActive;
		stateMachine.priority = priority;
		stateMachine.bSetScaleZero = bSetScaleZero;
		stateMachine.isUI = isUI;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSpawnAsyncTask_003Ed__9))]
	private UniTask<GameObject> SpawnAsyncTask(string path, Action<uint, GameObject> onComplete = null, Transform parent = null, bool defaultActive = true, LoadPriority priority = LoadPriority.Extra, bool instantiateAsync = false, bool setOriginAnchoredPosition = false, bool isUI = false)
	{
		_003CSpawnAsyncTask_003Ed__9 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.onComplete = onComplete;
		stateMachine.parent = parent;
		stateMachine.defaultActive = defaultActive;
		stateMachine.priority = priority;
		stateMachine.instantiateAsync = instantiateAsync;
		stateMachine.setOriginAnchoredPosition = setOriginAnchoredPosition;
		stateMachine.isUI = isUI;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask Preload(string path, LoadPriority priority = LoadPriority.Low)
	{
		bool isPreloadEnd = false;
		if (m_Preloader == null || m_Preloader.isDispose)
		{
			m_Preloader = AssetPreloader.Create("LoadComponent");
		}
		m_Preloader.SetAutoClear();
		m_Preloader.Preload<GameObject>(path, (bool _) =>
		{
			isPreloadEnd = true;
		}, EAssetOperationModule.UI, priority);
		await UniTask.WaitUntil(() => isPreloadEnd || m_Preloader == null || m_Preloader.isDispose);
	}

	public void Release()
	{
		foreach (uint loadInstanceId in m_loadInstanceIds)
		{
			PrefabManager.Instance.RecycleByLoader(loadInstanceId);
		}
		m_loadInstanceIds.Clear();
		m_Preloader?.Dispose();
		m_Preloader = null;
	}

	public override void OnReset()
	{
		Release();
	}
}
