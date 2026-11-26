using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public sealed class SceneLoadPipeline : ILoadPipeline
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public SceneLoadPipeline _003C_003E4__this;

		public int loadSeq;

		public GameObject obj;

		public string sceneKey;

		public Stopwatch sw;

		public bool isCallBack;

		internal void _003CLoadAndInstantiateAsync_003Eb__0(uint _, GameObject b)
		{
			try
			{
				if (_003C_003E4__this.m_disposed || loadSeq != _003C_003E4__this.m_loadSeq)
				{
					if (b != null)
					{
						PrefabManager.Instance.RecycleByLoader(b);
					}
					return;
				}
				obj = b;
				if (obj != null)
				{
					obj.SetActive(value: false);
					_003C_003E4__this.m_scenePrefabMap.set_Item(sceneKey, obj);
				}
				sw.Stop();
			}
			finally
			{
				isCallBack = true;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiateAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public SceneLoadPipeline _003C_003E4__this;

		public AssetLoadDataOption option;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SceneLoadPipeline sceneLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02df;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (sceneLoadPipeline.m_disposed || option == null)
				{
					result = LoadPipelineResult.Fail();
				}
				else
				{
					_003C_003E8__1.sceneKey = NormalizeScenePathKey(option.AssetPath);
					if (string.IsNullOrEmpty(_003C_003E8__1.sceneKey))
					{
						result = LoadPipelineResult.Fail();
					}
					else
					{
						_003C_003E8__1.loadSeq = ++sceneLoadPipeline.m_loadSeq;
						TimelineLoadMgr.ProfilerResName(_003C_003E8__1.sceneKey);
						if (!sceneLoadPipeline.m_scenePrefabMap.TryGetValue(_003C_003E8__1.sceneKey, out var value) || !(value != null))
						{
							Transform transform = (sceneLoadPipeline.m_root = ((option.Root != null) ? option.Root.transform : null));
							GameObject gameObject = transform?.Find("_HideRoot")?.gameObject;
							if (gameObject == null)
							{
								gameObject = new GameObject("_HideRoot");
								gameObject.SetActive(value: false);
								gameObject.transform.SetParent(transform, worldPositionStays: false);
								gameObject.transform.localPosition = Vector3.zero;
							}
							_003C_003E8__1.obj = null;
							if (option.isAsync)
							{
								_003C_003E8__1.isCallBack = false;
								_003C_003E8__1.sw = new Stopwatch();
								_003C_003E8__1.sw.Start();
								TimelineLoadMgr.TimelineLoader.SpawnAsync(_003C_003E8__1.sceneKey, (uint _, GameObject b) =>
								{
									try
									{
										if (_003C_003E8__1._003C_003E4__this.m_disposed || _003C_003E8__1.loadSeq != _003C_003E8__1._003C_003E4__this.m_loadSeq)
										{
											if (b != null)
											{
												PrefabManager.Instance.RecycleByLoader(b);
											}
										}
										else
										{
											_003C_003E8__1.obj = b;
											if (_003C_003E8__1.obj != null)
											{
												_003C_003E8__1.obj.SetActive(value: false);
												_003C_003E8__1._003C_003E4__this.m_scenePrefabMap.set_Item(_003C_003E8__1.sceneKey, _003C_003E8__1.obj);
											}
											_003C_003E8__1.sw.Stop();
										}
									}
									finally
									{
										_003C_003E8__1.isCallBack = true;
									}
								}, gameObject.transform, defaultActive: false, EAssetOperationModule.Lua, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
								goto IL_02e6;
							}
							try
							{
								_003C_003E8__1.obj = TimelineLoadMgr.TimelineLoader.Spawn(_003C_003E8__1.sceneKey, gameObject.transform, defaultActive: false, EAssetOperationModule.Lua);
								_003C_003E8__1.obj.SetActive(value: false);
								sceneLoadPipeline.m_scenePrefabMap.set_Item(_003C_003E8__1.sceneKey, _003C_003E8__1.obj);
							}
							finally
							{
								_ = 0;
							}
							goto IL_0381;
						}
						try
						{
							Transform transform2 = ((option.Root != null) ? option.Root.transform : null);
							if (transform2 != null && value.transform.parent != transform2)
							{
								value.transform.SetParent(transform2, worldPositionStays: false);
							}
							result = LoadPipelineResult.Loaded(value);
						}
						finally
						{
							_ = 0;
						}
					}
				}
				goto end_IL_000e;
				IL_0381:
				result = LoadPipelineResult.Loaded(_003C_003E8__1.obj);
				goto end_IL_000e;
				IL_02e6:
				if (!_003C_003E8__1.isCallBack)
				{
					if (!sceneLoadPipeline.m_disposed && _003C_003E8__1.loadSeq == sceneLoadPipeline.m_loadSeq)
					{
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_02df;
					}
					result = LoadPipelineResult.Fail();
				}
				else
				{
					if (!sceneLoadPipeline.m_disposed && _003C_003E8__1.loadSeq == sceneLoadPipeline.m_loadSeq)
					{
						goto IL_0381;
					}
					result = LoadPipelineResult.Fail();
				}
				goto end_IL_000e;
				IL_02df:
				awaiter.GetResult();
				goto IL_02e6;
				end_IL_000e:;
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

	private readonly Dictionary<string, GameObject> m_scenePrefabMap = new Dictionary<string, GameObject>(StringComparer.Ordinal);

	private Transform m_root;

	private int m_loadSeq;

	private bool m_disposed;

	private static string NormalizeScenePathKey(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		string text = path.Trim().Replace('\\', '/');
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiateAsync_003Ed__5))]
	public UniTask<LoadPipelineResult> LoadAndInstantiateAsync(AssetLoadDataOption option)
	{
		_003CLoadAndInstantiateAsync_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.option = option;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public GameObject GetLoadedScene(string sceneName)
	{
		string text = NormalizeScenePathKey(sceneName);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		m_scenePrefabMap.TryGetValue(text, out var value);
		return value;
	}

	public void HideOtherScenes(string keepSceneName)
	{
		if (m_scenePrefabMap == null)
		{
			return;
		}
		string text = NormalizeScenePathKey(keepSceneName);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in m_scenePrefabMap)
		{
			if (!(item.Key == text) && item.Value != null)
			{
				item.Value.SetActive(value: false);
			}
		}
	}

	public void Dispose()
	{
		if (m_disposed)
		{
			return;
		}
		m_disposed = true;
		m_loadSeq++;
		foreach (KeyValuePair<string, GameObject> item in m_scenePrefabMap)
		{
			if (item.Value != null)
			{
				PrefabManager.Instance.RecycleByLoader(item.Value);
			}
		}
		m_scenePrefabMap.Clear();
	}

	public void RecycleSceneAssets(string lastName, string curName)
	{
		string text = NormalizeScenePathKey(curName);
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, GameObject> item in m_scenePrefabMap)
		{
			if (item.Key != text)
			{
				if (item.Value != null)
				{
					item.Value.SetActive(value: false);
					PrefabManager.Instance.RecycleByLoader(item.Value);
				}
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			m_scenePrefabMap.Remove(item2);
		}
	}

	public bool SwitchLoadedScene(string previousSceneName, string newSceneName)
	{
		if (!TryActivateLoadedScene(previousSceneName, newSceneName, out var previousKey, out var newKey))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(previousKey) && string.Equals(previousKey, newKey, StringComparison.Ordinal))
		{
			return true;
		}
		RecycleSceneAssets(previousSceneName, newSceneName);
		return true;
	}

	public bool SwitchAndReleaseOtherScene(string newSceneName)
	{
		if (!TryActivateLoadedScene("", newSceneName, out var _, out var newKey))
		{
			return false;
		}
		ReleaseOtherScenes(newKey);
		return true;
	}

	private bool TryActivateLoadedScene(string previousSceneName, string newSceneName, out string previousKey, out string newKey)
	{
		previousKey = null;
		newKey = NormalizeScenePathKey(newSceneName);
		if (string.IsNullOrEmpty(newKey))
		{
			return false;
		}
		GameObject loadedScene = GetLoadedScene(newKey);
		if (loadedScene == null)
		{
			return false;
		}
		HideOtherScenes(newKey);
		if (Singleton<UISceneManager>.isInstanced)
		{
			UISceneManager.SetSceneVisible();
		}
		loadedScene.transform.SetParent(m_root);
		loadedScene.transform.localPosition = Vector3.zero;
		loadedScene.SetActive(value: true);
		previousKey = NormalizeScenePathKey(previousSceneName);
		return true;
	}

	private void ReleaseOtherScenes(string keepSceneName)
	{
		string text = NormalizeScenePathKey(keepSceneName);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, GameObject> item in m_scenePrefabMap)
		{
			if (!(item.Key == text))
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			UnloadScenePrefab(item2);
		}
	}

	public void ReleaseAllScenes()
	{
		if (m_disposed)
		{
			return;
		}
		m_loadSeq++;
		foreach (string item in new List<string>(m_scenePrefabMap.Keys))
		{
			UnloadScenePrefab(item);
		}
	}

	private void UnloadScenePrefab(string sceneKey)
	{
		if (!string.IsNullOrEmpty(sceneKey))
		{
			m_scenePrefabMap.TryGetValue(sceneKey, out var value);
			m_scenePrefabMap.Remove(sceneKey);
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
	}
}
