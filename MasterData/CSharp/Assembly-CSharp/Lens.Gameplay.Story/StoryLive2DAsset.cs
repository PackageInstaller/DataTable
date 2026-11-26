using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryLive2DAsset : ScriptableObject, IConfigSourceBeforeWrite
{
	[Serializable]
	public class StoryLive2DItem
	{
		public string matchNum;

		public string aniName;

		public string path;
	}

	public const string assetPath = "Config/StoryData/ast_storyLive2DConfig.asset";

	[AzurConfigIgnore]
	public StoryLive2DItem[] animItems;

	public Dictionary<VString4, string> pathDict;

	public void OnBeforeWrite()
	{
		pathDict = new Dictionary<VString4, string>();
		if (animItems == null)
		{
			return;
		}
		StoryLive2DItem[] array = animItems;
		foreach (StoryLive2DItem storyLive2DItem in array)
		{
			if (storyLive2DItem != null && !string.IsNullOrEmpty(storyLive2DItem.path))
			{
				pathDict.set_Item(GetKey(storyLive2DItem.matchNum, storyLive2DItem.aniName), storyLive2DItem.path);
			}
		}
	}

	public static VString4 GetKey(string matchNum, string aniName)
	{
		return new VString4(matchNum, aniName, string.Empty, string.Empty);
	}
}
