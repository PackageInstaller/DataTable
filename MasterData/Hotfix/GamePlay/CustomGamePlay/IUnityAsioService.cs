using System;
using CSnap.Core;
using UnityEngine;

namespace CustomGamePlay;

public interface IUnityAsioService : IAsioService, IService
{
	T LoadScriptObjectAsset<T>(string path) where T : ScriptableObject;

	void LoadAssetAsync<T>(string assetPath, Action<T, object> callback, object param) where T : ScriptableObject;
}
