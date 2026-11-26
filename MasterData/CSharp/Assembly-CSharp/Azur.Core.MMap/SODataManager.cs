using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Core.MMap;

public class SODataManager : IDisposable
{
	public const string SOBytesPath = "Assets/ResourcesAssets/Config/VString/SOBytes/sodata.bytes";

	private static SODataManager m_Instance;

	public static bool forceReadFromBytes;

	private SOBytesPool m_SoBytesPool;

	private SimpleMemoryStream m_MemoryStream;

	private SubMapStream m_MapStream;

	public static SODataManager Instance => m_Instance;

	private static bool readFromBytes
	{
		get
		{
			if (!forceReadFromBytes)
			{
				return Define.projectType == EProjectType.Bundle;
			}
			return true;
		}
	}

	public static void CreateInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new SODataManager();
			m_Instance.Init();
		}
	}

	private void Init()
	{
		string rawFilePath = VStringManager.GetRawFilePath("Assets/ResourcesAssets/Config/VString/SOBytes/sodata.bytes");
		if (!string.IsNullOrEmpty(rawFilePath))
		{
			m_SoBytesPool = new SOBytesPool(rawFilePath);
			if (readFromBytes)
			{
				m_SoBytesPool.BeginRead();
			}
			m_MemoryStream = new SimpleMemoryStream(null, canWrite: false);
			m_MapStream = m_SoBytesPool.CreateSubMapStream();
		}
	}

	public static T GetSOData<T>(string assetPath) where T : ISOData, new()
	{
		VString vsPath = VString.AssetPathToVString(assetPath);
		if (!vsPath.isValid)
		{
			MJLog.LogError("SODataManager.GetSOData Error: {0} not exists!", assetPath, ELogModule.MMap);
			return default;
		}
		return GetSOData<T>(vsPath);
	}

	public static T GetSOData<T>(VString vsPath) where T : ISOData, new()
	{
		if (!vsPath.isValid)
		{
			MJLog.LogError("SODataManager.GetSOData Error: VString {0} not exists!", vsPath.key, ELogModule.MMap);
			return default;
		}
		if (readFromBytes)
		{
			return Instance.LoadSODataFromBytes<T>(vsPath);
		}
		return Instance.LoadSODataFromSource<T>(vsPath);
	}

	private T LoadSODataFromSource<T>(VString vsPath) where T : ISOData, new()
	{
		ScriptableObject scriptableObject = null;
		T result = new T();
		if (Application.isPlaying)
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ScriptableObject>(vsPath.value, EAssetOperationModule.SOData);
			scriptableObject = assetOperation.GetAsset<ScriptableObject>();
			result.FromSource(scriptableObject);
			assetOperation.Dispose();
		}
		return result;
	}

	private T LoadSODataFromBytes<T>(VString vsPath) where T : ISOData, new()
	{
		try
		{
			if (m_SoBytesPool.ReadBytes(vsPath, m_MapStream) <= 0)
			{
				MJLog.LogError("LoadSODataFromBytes failed, bytes not existed: {0}", vsPath.key);
				return default;
			}
			T result = new T();
			result.FromBytes(m_MapStream);
			return result;
		}
		catch (Exception)
		{
			Debug.LogError($"LoadSODataFromBytes error: Path {vsPath.key}");
			throw;
		}
	}

	public byte[] ReadBytes(VString vsPath)
	{
		int num = m_SoBytesPool.ReadBytes(vsPath, m_MapStream);
		if (num <= 0)
		{
			MJLog.LogError("LoadSODataFromBytes failed, bytes not existed: {0}", vsPath.key);
			return null;
		}
		byte[] array = new byte[num];
		m_MapStream.Read(array);
		return array;
	}

	public void Dispose()
	{
		m_SoBytesPool?.Dispose();
		m_SoBytesPool = null;
		m_MapStream = null;
		m_MemoryStream?.Dispose();
		m_MemoryStream = null;
	}

	public static void DestroyInstance()
	{
		m_Instance?.Dispose();
		m_Instance = null;
	}
}
