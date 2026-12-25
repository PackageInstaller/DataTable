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

	public BattleResourceRequest(string p1, Type p2, BattleResourcePriority p3, BattleResourceScope p4, BattleResourceWarmupType p5, string p6)
	{
		Path = p1;
		AssetType = p2;
		Priority = p3;
		Scope = p4;
		WarmupType = p5;
		AddSource(p6);
	}

	public bool Merge(BattleResourcePriority p1, BattleResourceWarmupType p2, string p3)
	{
		bool flag = false;
		if (p1 < Priority)
		{
			Priority = p1;
			flag = true;
		}
		if (p2 > WarmupType)
		{
			WarmupType = p2;
			flag = true;
		}
		return AddSource(p3) | flag;
	}

	public static string GetKey(string p1, Type p2)
	{
		return p1 + "|" + ((p2 == null) ? typeof(UnityEngine.Object).FullName : p2.FullName);
	}

	private bool AddSource(string p1)
	{
		if (string.IsNullOrEmpty(p1) || Sources.Contains(p1))
		{
			return false;
		}
		Sources.Add(p1);
		return true;
	}
}
