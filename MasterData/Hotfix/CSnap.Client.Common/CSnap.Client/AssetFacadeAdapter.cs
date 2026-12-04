using System;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public static class AssetFacadeAdapter
{
	public static GameObject InstantiateGameObject(string assetPath, Transform parent = null)
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			return AssetFacade4Battle.InstantiateGameObject(assetPath, parent);
		}
		return AssetFacade4Lobby.InstantiateGameObject(assetPath, parent);
	}

	public static Sprite LoadSprite(string path)
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			return AssetFacade4Battle.LoadSprite(path);
		}
		return AssetFacade4Lobby.LoadSprite(path);
	}

	public static void AsyncLoadSprite(string path, Action<IUserAsset, object> callback, object param = null)
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			AssetFacade4Battle.LoadSpriteAsync(path, callback, param);
		}
		else
		{
			AssetFacade4Lobby.LoadSpriteAsync(path, callback, param);
		}
	}

	public static void AsyncLoadTexture(string path, Action<IUserAsset, object> callback, object param = null)
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			AssetFacade4Battle.LoadAssetAsync<Texture>(path, callback, param);
		}
		else
		{
			AssetFacade4Lobby.LoadAssetAsync<Texture>(path, callback, param);
		}
	}

	public static T LoadAsset<T>(string assetPath) where T : UnityEngine.Object
	{
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			return AssetFacade4Battle.LoadAsset<T>(assetPath);
		}
		return AssetFacade4Lobby.LoadAsset<T>(assetPath);
	}

	public static void AsyncInstantiateGameObject(string assetPath, Action<GameObject, object> callback, object param = null, Transform parent = null)
	{
		Transform parent2 = ((parent == null) ? MainCamera.inst.transform : parent);
		if (GameStateAdapter.IsLoadingBattleOrInBattleGame)
		{
			AssetFacade4Battle.AsyncInstantiateGameObject(assetPath, callback, param, parent2);
		}
		else
		{
			AssetFacade4Lobby.AsyncInstantiateGameObject(assetPath, callback, param, parent2);
		}
	}

	public static void DestroyGameObject(GameObject unityGameObject)
	{
		AssetFacade4Battle.DestroyGameObject(unityGameObject);
		AssetFacade4Lobby.DestroyGameObject(unityGameObject);
	}
}
