using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ResManager : FrameMonoModule
{
	private ResManifest _resManifest;

	private Dictionary<string, IRes>[] _allResMap;

	private List<IRes> _allResList;

	[SerializeField]
	private int _curCoroutineCount;

	private const int MaxCoroutineCount = 8;

	private readonly Queue<IEnumeratorTask> _resIEnumeratorTaskStack = new Queue<IEnumeratorTask>();

	private bool _isResMapDirty;

	internal static ConcurrentQueue<Action> mainThreadActionQue = new ConcurrentQueue<Action>();

	internal static event Action _notifyResManagerClear;

	protected override void OnInit()
	{
		InitManager();
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	protected override void OnEnterGame()
	{
	}

	protected override void OnShutdown()
	{
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
	}

	protected virtual void InitManager()
	{
		_notifyResManagerClear = ClearOnUpdate;
		_allResList = new List<IRes>();
		_allResMap = new Dictionary<string, IRes>[Enum.GetNames(typeof(ResType)).Length];
		for (int i = 0; i < _allResMap.Length; i++)
		{
			_allResMap[i] = new Dictionary<string, IRes>();
		}
		AssetBundleUtility.SetAssetBundleDecryptKey(AssetBundleUtility.GetAssetBundleKey());
	}

	public bool InitAssetBundle()
	{
		_resManifest = new ResManifest();
		AssetBundle assetBundle = AssetBundle.LoadFromFile(Singleton<FilePathHelper>.Instance.GetBundlePath("resmainfest.ab", out var _), 0u, 16uL);
		if (assetBundle == null)
		{
			return false;
		}
		TextAsset textAsset = assetBundle.LoadAsset<TextAsset>("resmanifest.bytes");
		if (textAsset == null)
		{
			assetBundle.Unload(unloadAllLoadedObjects: true);
			return false;
		}
		using (MemoryStream input = new MemoryStream(textAsset.bytes))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			_resManifest.Load(binaryReader);
			binaryReader.Close();
		}
		assetBundle.Unload(unloadAllLoadedObjects: true);
		return true;
	}

	public virtual void OnUpdate(float deltaTime, float unscaleDeltaTime)
	{
		if (_isResMapDirty)
		{
			RemoveUnusedRes();
		}
		Action result;
		while (mainThreadActionQue.TryDequeue(out result))
		{
			result?.Invoke();
		}
	}

	public IRes GetRes(string assetName, ResType resType, bool CreateNew = false)
	{
		IRes value = null;
		if (_allResMap[(int)resType].TryGetValue(assetName, out value))
		{
			return value;
		}
		if (CreateNew)
		{
			value = ResFactory.Create(assetName, resType);
			if (value != null)
			{
				_allResMap[(int)resType].Add(assetName, value);
				_allResList.Add(value);
			}
		}
		return value;
	}

	private void OnIEnumeratorTaskFinish()
	{
		_curCoroutineCount--;
		TryStartNextIEnumeratorTask();
	}

	public void PushIEnumeratorTask(IEnumeratorTask task)
	{
		if (task != null)
		{
			_resIEnumeratorTaskStack.Enqueue(task);
			TryStartNextIEnumeratorTask();
		}
	}

	private void TryStartNextIEnumeratorTask()
	{
		if (_resIEnumeratorTaskStack.Count != 0 && _curCoroutineCount < 8)
		{
			IEnumeratorTask enumeratorTask = _resIEnumeratorTaskStack.Dequeue();
			_curCoroutineCount++;
			FrameworkEntry.MonoDriver.StartCoroutine(enumeratorTask.DoIEnumeratorTask(OnIEnumeratorTaskFinish));
		}
	}

	public static void NotifyResManagerClear()
	{
		_notifyResManagerClear?.Invoke();
	}

	private void ClearOnUpdate()
	{
		_isResMapDirty = true;
	}

	public void RemoveUnusedRes()
	{
		if (!_isResMapDirty)
		{
			return;
		}
		_isResMapDirty = false;
		for (int num = _allResList.Count - 1; num >= 0; num--)
		{
			IRes res = _allResList[num];
			if (res.RefCount <= 0 && res.State != ResState.Loading && res.ReleaseRes())
			{
				int resType = (int)res.ResType;
				_allResList.RemoveAt(num);
				_allResMap[resType].Remove(res.AssetName);
				res.Put2Pool();
			}
		}
		RemoveUnusedRes();
	}

	public string GetBundleName(string assetPath)
	{
		return _resManifest.GetBundleName(assetPath);
	}

	public bool ContainsBundle(string bundle)
	{
		return _resManifest.ContainsBundle(bundle);
	}

	public bool ContainsAsset(string assetPath)
	{
		return _resManifest.ContainsAsset(assetPath);
	}

	public void GetBundleDependences(string bundleName, List<string> depsList)
	{
		_resManifest.GetBundleDependences(bundleName, depsList);
	}
}
