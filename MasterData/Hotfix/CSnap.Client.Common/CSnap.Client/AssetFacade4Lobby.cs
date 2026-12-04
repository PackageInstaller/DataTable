#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public static class AssetFacade4Lobby
{
	private static AssetCtrl _assetCtrl = new AssetCtrl();

	private static GameObjectPool _gameObjectPoolInstance;

	public static GameObjectPool GameObjectPoolInstance
	{
		get
		{
			if (_gameObjectPoolInstance == null)
			{
				_gameObjectPoolInstance = new GameObject("LobbyGameObjectPool").AddComponent<GameObjectPool>();
				UnityEngine.Object.DontDestroyOnLoad(_gameObjectPoolInstance);
				_gameObjectPoolInstance.DoInstantiate = InstantiateGameObject;
				_gameObjectPoolInstance.AsyncDoInstantiate = AsyncInstantiateGameObject;
				_gameObjectPoolInstance.DoDestroy = DestroyGameObject;
			}
			return _gameObjectPoolInstance;
		}
	}

	public static void Print()
	{
		_assetCtrl.Print();
	}

	public static T LoadAsset<T>(string assetPath) where T : UnityEngine.Object
	{
		return _assetCtrl.LoadAsset<T>(assetPath);
	}

	public static GameObject InstantiateGameObject(string assetPath)
	{
		return _assetCtrl.InstantiateGameObject(assetPath);
	}

	public static GameObject InstantiateGameObject(string assetPath, Transform parent = null)
	{
		return _assetCtrl.InstantiateGameObject(assetPath, parent);
	}

	public static Sprite LoadSprite(string assetPath)
	{
		return _assetCtrl.LoadSprite(assetPath);
	}

	public static void LoadSpriteAsync(string assetPath, Action<IUserAsset, object> callback, object param = null)
	{
		_assetCtrl.LoadSpriteAsync(assetPath, callback, param);
	}

	public static void DestroyGameObject(GameObject unityGameObject)
	{
		_assetCtrl.DestroyGameObject(unityGameObject);
	}

	public static void AsyncInstantiateGameObject(string assetPath, Action<GameObject, object> callback, object param = null, Transform parent = null)
	{
		LoadAssetAsync<GameObject>(assetPath, (IUserAsset asset, object data) =>
		{
			GameObjectEncasing gameObjectEncasing = AssetBundleManager.Instantiate(asset, parent);
			if (gameObjectEncasing == null)
			{
				CSnapLogInstance.Error("Instantiate failed , assetPath is " + assetPath);
				callback(null, data);
			}
			else
			{
				callback(gameObjectEncasing.obj, data);
			}
			_assetCtrl.ReduceRef(asset);
		}, param);
	}

	public static IUserAsset LoadAssetAsync<T>(string assetPath, Action<IUserAsset, object> callback, object param) where T : UnityEngine.Object
	{
		return _assetCtrl.LoadAssetAsync<T>(assetPath, callback, param);
	}

	public static void AssertAsset(string assetPath)
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			CSnapLogInstance.Error("[Asset][AssetFacade4Lobby]: Already InBattleGame, load by AssetFacade4Lobby, Why?! load:{0}", assetPath);
		}
	}

	public static void Clear()
	{
		_assetCtrl.Clear();
	}

	public static void ClearObjectPool()
	{
		_gameObjectPoolInstance?.Clear();
	}
}
