using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceRequest
{
	public string Path;

	public Type AssetType;

	public BattleResourcePriority Priority;

	public BattleResourceScope Scope;

	public BattleResourceWarmupType WarmupType;

	public readonly List<string> Sources = new List<string>();

	public string Key => GetKey(Path, AssetType);

	public BattleResourceRequest(string _1, Type _1, BattleResourcePriority _1, BattleResourceScope _1, BattleResourceWarmupType _1, string _1)
	{
		Path = _1;
		AssetType = _1;
		Priority = _1;
		Scope = _1;
		WarmupType = _1;
		AddSource(_1);
	}

	public bool Merge(BattleResourcePriority _1, BattleResourceWarmupType _1, string _1)
	{
		bool flag = false;
		if (_1 < Priority)
		{
			Priority = _1;
			flag = true;
		}
		if (_1 > WarmupType)
		{
			WarmupType = _1;
			flag = true;
		}
		return AddSource(_1) | flag;
	}

	public static string GetKey(string _1, Type _1)
	{
		return _1 + "|" + ((_1 == null) ? typeof(UnityEngine.Object).FullName : _1.FullName);
	}

	private bool AddSource(string _1)
	{
		if (string.IsNullOrEmpty(_1) || Sources.Contains(_1))
		{
			return false;
		}
		Sources.Add(_1);
		return true;
	}
}
