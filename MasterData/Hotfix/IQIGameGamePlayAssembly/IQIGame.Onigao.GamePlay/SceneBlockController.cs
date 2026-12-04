using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SceneBlockController : IDisposable
{
	private float _blockCheckTimer;

	private ISceneBlockAdapter _sceneBlockAdapter;

	private SceneBlockConfig _sceneBlockConfig;

	private Dictionary<int, SceneBlock> _sceneBlocks = new Dictionary<int, SceneBlock>();

	private HashSet<int> _needDeleteBlocks = new HashSet<int>();

	private readonly List<SceneBlock> _blockLoadQueue = new List<SceneBlock>();

	private readonly HashSet<int> _blockInLoading = new HashSet<int>();

	private float _blockLoadTimer;

	private Action<bool, GameObject> _onSceneBlockChanged;

	private int blockSize => _sceneBlockConfig.customBlockSize;

	public SceneBlockController(ISceneBlockAdapter sceneBlockAdapter, SceneBlockConfig sceneBlockConfig, Action<bool, GameObject> onSceneBlockChanged)
	{
		_sceneBlockAdapter = sceneBlockAdapter;
		_sceneBlockConfig = sceneBlockConfig;
		_onSceneBlockChanged = onSceneBlockChanged;
	}

	public void ChangeSceneName(string originalSceneName, string sceneName)
	{
		_sceneBlockConfig.originalSceneName = originalSceneName;
		_sceneBlockConfig.sceneName = sceneName;
	}

	public UniTask LoadSceneBlockOnceAsync(Vector3 pos)
	{
		CalcBlockIndex(pos, out var x, out var y, out var fx, out var fy);
		_needDeleteBlocks.Clear();
		_needDeleteBlocks.AddRangeKey(_sceneBlocks);
		List<UniTask> list = new List<UniTask>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				int num = x + i;
				int num2 = y + j;
				if (num < 0 || num >= _sceneBlockConfig.sizeX || num2 < 0 || num2 >= _sceneBlockConfig.sizeY)
				{
					continue;
				}
				int num3 = SceneBlockUtility.SceneBlockXY2Id(num, num2);
				if (!_sceneBlocks.ContainsKey(num3))
				{
					SceneBlock sceneBlock = ClassPool.Get<SceneBlock>();
					sceneBlock.InitSceneBlock(num3, num, num2, _sceneBlockConfig);
					if (sceneBlock.CheckHasBlockResource())
					{
						list.Add(LoadSceneBlock(sceneBlock));
					}
					_sceneBlocks.Add(num3, sceneBlock);
				}
				else
				{
					_needDeleteBlocks.Remove(num3);
				}
			}
		}
		UnloadSceneBlockOutRange(fx, fy);
		return UniTask.WhenAll(list.ToArray());
	}

	private void UpdateSceneBlockLoad(Vector3 pos)
	{
		CalcBlockIndex(pos, out var x, out var y, out var fx, out var fy);
		_needDeleteBlocks.Clear();
		_needDeleteBlocks.AddRangeKey(_sceneBlocks);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				int num = x + i;
				int num2 = y + j;
				if (num < 0 || num >= _sceneBlockConfig.sizeX || num2 < 0 || num2 >= _sceneBlockConfig.sizeY)
				{
					continue;
				}
				int num3 = SceneBlockUtility.SceneBlockXY2Id(num, num2);
				if (!_sceneBlocks.ContainsKey(num3))
				{
					SceneBlock sceneBlock = ClassPool.Get<SceneBlock>();
					sceneBlock.InitSceneBlock(num3, num, num2, _sceneBlockConfig);
					if (sceneBlock.CheckHasBlockResource())
					{
						_blockLoadQueue.Add(sceneBlock);
						_blockInLoading.Add(sceneBlock.id);
					}
					_sceneBlocks.Add(num3, sceneBlock);
				}
				else
				{
					_needDeleteBlocks.Remove(num3);
				}
			}
		}
		UnloadSceneBlockOutRange(fx, fy);
	}

	private void CalcBlockIndex(Vector3 pos, out int x, out int y, out float fx, out float fy)
	{
		fx = Mathf.Abs(pos.x + _sceneBlockConfig.offsetPosition.x) / (float)blockSize;
		fy = Mathf.Abs(pos.z + _sceneBlockConfig.offsetPosition.y) / (float)blockSize;
		x = Mathf.FloorToInt(fx);
		y = Mathf.FloorToInt(fy);
	}

	private async UniTask LoadSceneBlock(SceneBlock sceneBlock)
	{
		await sceneBlock.LoadSceneBlockAsync();
		if (sceneBlock.gameObject != null)
		{
			_onSceneBlockChanged?.Invoke(arg1: false, sceneBlock.gameObject);
		}
	}

	private void UnLoadSceneBlock(SceneBlock sceneBlock)
	{
		if (sceneBlock.gameObject != null)
		{
			_onSceneBlockChanged?.Invoke(arg1: true, sceneBlock.gameObject);
		}
		int id = sceneBlock.id;
		if (_blockInLoading.Contains(id))
		{
			_blockInLoading.Remove(id);
			_blockLoadQueue.Remove(sceneBlock);
		}
		ClassPool.Put(sceneBlock);
		_sceneBlocks.Remove(id);
	}

	private void UnloadSceneBlockOutRange(float fx, float fy)
	{
		if (_needDeleteBlocks.Count <= 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (int needDeleteBlock in _needDeleteBlocks)
		{
			if (!_sceneBlocks.TryGetValue(needDeleteBlock, out var value))
			{
				continue;
			}
			if (value.loadState == SceneBlockLoadState.Init)
			{
				UnLoadSceneBlock(value);
				continue;
			}
			float num = Mathf.Max(0f, Mathf.Abs(fx - ((float)value.x + 0.5f)) - 1f - 0.5f);
			float num2 = Mathf.Max(0f, Mathf.Abs(fy - ((float)value.y + 0.5f)) - 1f - 0.5f);
			if (num > 1f || num2 > 1f)
			{
				UnLoadSceneBlock(value);
			}
			else if (!(realtimeSinceStartup < value.existTime))
			{
				float num3 = 1.6f / (float)blockSize;
				if (num > num3 || num2 > num3)
				{
					UnLoadSceneBlock(value);
				}
			}
		}
	}

	public void CancelAndRemoveLoadingBlock()
	{
		foreach (SceneBlock item in _blockLoadQueue)
		{
			ClassPool.Put(item);
			_sceneBlocks.Remove(item.id);
		}
		_blockLoadQueue.Clear();
		_blockInLoading.Clear();
	}

	private void LoadQueueUpdate(float deltaTime)
	{
		if (_blockLoadQueue.Count == 0)
		{
			return;
		}
		if (_blockLoadTimer > 0f)
		{
			_blockLoadTimer -= deltaTime;
			return;
		}
		SceneBlock sceneBlock = _blockLoadQueue.get_Item(0);
		switch (sceneBlock.loadState)
		{
		case SceneBlockLoadState.Init:
			LoadSceneBlock(sceneBlock).Forget();
			break;
		case SceneBlockLoadState.LoadComplete:
			_blockLoadQueue.Remove(sceneBlock);
			_blockInLoading.Remove(sceneBlock.id);
			_blockLoadTimer = 0.2f;
			break;
		case SceneBlockLoadState.Loading:
			break;
		}
	}

	public void Update(float deltaTime)
	{
		LoadQueueUpdate(deltaTime);
		_blockCheckTimer += deltaTime;
		if (!(_blockCheckTimer < 0.25f))
		{
			_blockCheckTimer = 0f;
			Vector3 centerPosition = _sceneBlockAdapter.GetCenterPosition();
			UpdateSceneBlockLoad(centerPosition);
		}
	}

	public void ClearAllBlock()
	{
		foreach (SceneBlock value in _sceneBlocks.Values)
		{
			ClassPool.Put(value);
		}
		_sceneBlocks.Clear();
		_blockLoadQueue.Clear();
		_blockInLoading.Clear();
		_needDeleteBlocks.Clear();
		_blockLoadTimer = 0f;
		_blockCheckTimer = 0f;
	}

	public async UniTask AwaitForLoadingOnUpdate()
	{
		if (_blockCheckTimer == 0f)
		{
			await UniTask.DelayFrame(1);
		}
		else
		{
			float val = 0.25f - _blockCheckTimer;
			val = Math.Max(0f, val);
			if (val > 0f)
			{
				await UniTask.Delay((int)(val * 1000f));
			}
		}
		await UniTask.WaitUntil(NoLoadingBlocks);
	}

	private bool NoLoadingBlocks()
	{
		return _blockLoadQueue.Count == 0;
	}

	public void Dispose()
	{
		ClearAllBlock();
	}
}
