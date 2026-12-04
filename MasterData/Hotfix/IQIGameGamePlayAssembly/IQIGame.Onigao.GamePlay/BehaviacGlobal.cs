using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using behaviac;

namespace IQIGame.Onigao.GamePlay;

public class BehaviacGlobal : Singleton<BehaviacGlobal>
{
	private Dictionary<int, BehaviacManager> _managers = new Dictionary<int, BehaviacManager>();

	private Dictionary<string, byte[]> _allConfigs = new Dictionary<string, byte[]>();

	private Dictionary<int, List<string>> _moduleMap = new Dictionary<int, List<string>>();

	private Dictionary<string, int> _pathCount = new Dictionary<string, int>();

	private static int _idGen;

	private bool _isActive;

	public Func<string, byte[]> loadConfig { get; private set; }

	private BehaviacGlobal()
	{
	}

	public void Init(Func<string, byte[]> loadConfigFunc)
	{
		if (!_isActive)
		{
			_isActive = true;
			loadConfig = loadConfigFunc;
			CustomBehaviacLoader.CoverLoader();
			Workspace.Instance.FilePath = "Res/13_Behaviac";
			Workspace.Instance.MetaFile = "Behaviac";
			Workspace.Instance.FileFormat = Workspace.EFileFormat.EFF_bson;
			ManagerCenter.MonoDriver.onApplicationQuitEvent += Shutdown;
		}
	}

	public BehaviacManager CreateManager(float updateInterval)
	{
		int num = GenModuleId();
		BehaviacManager behaviacManager = new BehaviacManager(num, updateInterval);
		_managers.set_Item(num, behaviacManager);
		return behaviacManager;
	}

	public void ReleaseManager(BehaviacManager manager)
	{
		int id = manager.id;
		manager.Dispose();
		RemoveConfig(id);
		_managers.Remove(id);
	}

	private int GenModuleId()
	{
		return ++_idGen;
	}

	public void AddPath(int id, string path)
	{
		if (!_moduleMap.TryGetValue(id, out var value))
		{
			value = new List<string>();
			_moduleMap.set_Item(id, value);
		}
		if (!value.Contains(path))
		{
			value.Add(path);
			if (_pathCount.TryGetValue(path, out var value2))
			{
				_pathCount.set_Item(path, value2 + 1);
			}
			else
			{
				_pathCount.set_Item(path, 1);
			}
		}
	}

	private void RemoveConfig(int id)
	{
		if (!_moduleMap.TryGetValue(id, out var value))
		{
			return;
		}
		foreach (string item in value)
		{
			if (!_pathCount.TryGetValue(item, out var value2))
			{
				LogGame.LogError("Path count is missing. path: " + item);
				continue;
			}
			value2--;
			if (value2 > 0)
			{
				_pathCount.set_Item(item, value2);
				continue;
			}
			_pathCount.Remove(item);
			_allConfigs.Remove(item);
		}
		value.Clear();
		_moduleMap.Remove(id);
	}

	public byte[] GetBtContent(string fileName)
	{
		byte[] value = null;
		if (_allConfigs.TryGetValue(fileName, out value))
		{
			return value;
		}
		try
		{
			value = loadConfig(fileName);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		if (value != null)
		{
			_allConfigs.set_Item(fileName, value);
		}
		return value;
	}

	public void Shutdown()
	{
		if (_isActive)
		{
			_isActive = false;
			ManagerCenter.MonoDriver.onApplicationQuitEvent -= Shutdown;
			if (Workspace.Instance.IsInited)
			{
				Workspace.Instance.Cleanup();
			}
			_allConfigs.Clear();
			_managers.Clear();
			_pathCount.Clear();
			_moduleMap.Clear();
		}
	}
}
