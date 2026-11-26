using System;
using System.IO;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AniItem
{
	public string groupName;

	public string name;

	public string matchNum;

	public string suffix;

	public string aniName;

	public string path;

	public string guid;

	public AniItem(string groupName, string name, string matchNum, string aniName, AnimationClip item)
	{
		this.groupName = groupName;
		this.matchNum = matchNum;
		this.aniName = aniName;
		this.name = name;
		SetItem(item);
	}

	public AniItem(string groupName, string name, string matchNum, string suffix, string aniName, string path, string guid)
	{
		this.groupName = groupName;
		this.matchNum = matchNum;
		this.suffix = suffix;
		this.aniName = aniName;
		this.name = name;
		this.path = path;
		this.guid = guid;
	}

	public bool Check()
	{
		if (!string.IsNullOrEmpty(groupName) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(matchNum) && !string.IsNullOrEmpty(aniName) && !string.IsNullOrEmpty(path) && !string.IsNullOrEmpty(guid))
		{
			return File.Exists(Path.GetFullPath(path));
		}
		return false;
	}

	public void SetItem(AnimationClip clip)
	{
	}

	public void SetItem(string path, string guid)
	{
	}

	public AnimationClip GetClip()
	{
		_ = Define.projectType;
		return null;
	}
}
