using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySpineAsset : ScriptableObject, IConfigSourceBeforeWrite
{
	[Serializable]
	public class StorySpineItem
	{
		public string matchNum;

		public string aniName;

		public string path;
	}

	public const string assetPath = "Config/StoryData/ast_storySpineConfig.asset";

	[AzurConfigIgnore]
	public StorySpineItem[] animItems;

	public Dictionary<VString4, string> pathDict;

	public void OnBeforeWrite()
	{
		pathDict = new Dictionary<VString4, string>();
		if (animItems == null)
		{
			return;
		}
		StorySpineItem[] array = animItems;
		foreach (StorySpineItem storySpineItem in array)
		{
			if (storySpineItem != null && !string.IsNullOrEmpty(storySpineItem.path))
			{
				pathDict.set_Item(GetKey(storySpineItem.matchNum, storySpineItem.aniName), storySpineItem.path);
			}
		}
	}

	public static VString4 GetKey(string matchNum, string aniName)
	{
		return new VString4(matchNum, aniName, string.Empty, string.Empty);
	}
}
