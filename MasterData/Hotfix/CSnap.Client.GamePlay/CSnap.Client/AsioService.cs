#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;
using CustomGamePlay;
using Newtonsoft.Json;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class AsioService : IUnityAsioService, IAsioService, IService
{
	public EServiceType ServiceType => EServiceType.AsioService;

	public string GetApplicationDataPath()
	{
		return Application.dataPath;
	}

	public void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public byte[] ReadFileByte(string filePath, string suffix = "")
	{
		_ = string.Empty;
		string empty = string.Empty;
		empty = filePath.Replace(".", "/") + "." + suffix;
		empty = Application.dataPath + "/" + empty;
		try
		{
			if (string.IsNullOrEmpty(empty))
			{
				return null;
			}
			if (!File.Exists(empty))
			{
				return null;
			}
			File.SetAttributes(empty, FileAttributes.Normal);
			return File.ReadAllBytes(empty);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public string ReadFileText(string filePath, string suffix = "")
	{
		filePath = filePath + "." + suffix;
		string result = string.Empty;
		TextAsset textAsset = Resources.Load<TextAsset>(filePath);
		if (textAsset != null)
		{
			result = textAsset.text;
		}
		return result;
	}

	public void Reset()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
	}

	public T FromJson<T>(string json)
	{
		try
		{
			T? val = JsonConvert.DeserializeObject<T>(json);
			if (val == null)
			{
				Log.Error($"FromJson {typeof(T)} deserialize null");
			}
			return val;
		}
		catch (Exception ex)
		{
			Log.Error($"FromJson {typeof(T)} deserialize exception : {ex.Message}");
			return default;
		}
	}

	public string ToJson(object obj)
	{
		return JsonConvert.SerializeObject(obj, Formatting.Indented);
	}

	public T ReadJson<T>(TextReader textReader)
	{
		try
		{
			T? val = JsonConvert.DeserializeObject<T>(textReader.ReadToEnd());
			if (val == null)
			{
				Log.Error($"ReadJson {typeof(T)} deserialize null");
			}
			return val;
		}
		catch (Exception ex)
		{
			Log.Error($"ReadJson {typeof(T)} deserialize exception : {ex.Message}");
			return default;
		}
	}

	public void WriteJson(object obj, TextWriter textWriter)
	{
		textWriter?.Write(JsonConvert.SerializeObject(obj, Formatting.Indented));
	}

	public T LoadScriptObjectAsset<T>(string path) where T : ScriptableObject
	{
		ScriptableObject scriptableObject = AssetFacade4Battle.LoadAsset<ScriptableObject>(path);
		if ((object)scriptableObject == null)
		{
			Log.Error("[LoadScriptObjectAsset]Don't have Asset:" + path);
		}
		return scriptableObject as T;
	}

	public void LoadAssetAsync<T>(string assetPath, Action<T, object> callback, object param) where T : ScriptableObject
	{
		AssetFacade4Battle.LoadAssetAsync<ScriptableObject>(assetPath, (IUserAsset userAsset, object actionParam) =>
		{
			if (userAsset == null)
			{
				Log.Error("[LoadAssetAsync]:------------------" + assetPath + " 资源加载异常，回调将无法触发，请检查配置-----------");
			}
			else
			{
				T assetObject = userAsset.GetAssetObject<T>();
				if (assetObject != null)
				{
					callback?.Invoke(assetObject, param);
				}
			}
		}, param);
	}
}
