using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SceneBlock : IReusableClass, IDisposable
{
	private SceneBlockConfig _sceneBlockConfig;

	private uint _waiterTimer;

	private object _loadRequest;

	public int id { get; private set; }

	public int x { get; private set; }

	public int y { get; private set; }

	public GameObject gameObject { get; private set; }

	public ResLoader resLoader { get; private set; }

	public string assetPath { get; private set; }

	public float existTime { get; private set; }

	public SceneBlockLoadState loadState { get; private set; }

	public uint MaxStore => 20u;

	public void InitSceneBlock(int id, int x, int y, SceneBlockConfig sceneBlockConfig)
	{
		this.id = id;
		this.x = x;
		this.y = y;
		_sceneBlockConfig = sceneBlockConfig;
		resLoader = ResLoader.Create();
		assetPath = GetSceneBlockPrefabPath();
	}

	private string GetSceneBlockPrefabPath()
	{
		return PathConstant.GetSceneBlockPrefabPath(_sceneBlockConfig.originalSceneName, _sceneBlockConfig.sceneName, x + 1, y + 1);
	}

	public bool CheckHasBlockResource()
	{
		return ManagerCenter.Res.ContainsAsset(assetPath);
	}

	public async UniTask LoadSceneBlockAsync()
	{
		object request = (_loadRequest = new object());
		loadState = SceneBlockLoadState.Loading;
		existTime = Time.realtimeSinceStartup + 3f + (float)UnityEngine.Random.Range(0, 1);
		try
		{
			GameObject prefab = await resLoader.LoadABAssetAwait<GameObject>(assetPath);
			if (_loadRequest == request && !(prefab == null))
			{
				_waiterTimer = Singleton<TimerManager>.Instance.StartOneTimer(1f, TimerType.Frame);
				await _waiterTimer.AwaitTimer();
				if (_loadRequest == request)
				{
					_waiterTimer = 0u;
					InitSceneBlockObject(prefab);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_loadRequest == request)
			{
				_loadRequest = null;
				loadState = SceneBlockLoadState.LoadComplete;
			}
		}
	}

	private void InitSceneBlockObject(GameObject prefab)
	{
		if (!(prefab == null))
		{
			gameObject = UnityExtension.Instantiate(prefab, _sceneBlockConfig.sceneRoot);
		}
	}

	public void Dispose()
	{
		_loadRequest = null;
		id = 0;
		x = 0;
		y = 0;
		existTime = 0f;
		if (this.resLoader != null)
		{
			ResLoader resLoader = this.resLoader;
			this.resLoader = null;
			resLoader.Put2Pool();
		}
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
			gameObject = null;
		}
		if (_waiterTimer != 0)
		{
			uint waiterTimer = _waiterTimer;
			_waiterTimer = 0u;
			waiterTimer.StopTimer();
		}
		_sceneBlockConfig = null;
		assetPath = null;
		loadState = SceneBlockLoadState.Init;
	}

	public void OnReset()
	{
		Dispose();
	}
}
