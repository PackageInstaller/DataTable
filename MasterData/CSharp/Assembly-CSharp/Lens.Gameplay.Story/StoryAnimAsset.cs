using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryAnimAsset : ScriptableObject, IConfigSourceBeforeWrite
{
	[Serializable]
	public class StoryAnimItem
	{
		public string matchNum;

		public string groupName;

		public string aniName;

		public string path;

		public string lang;

		private AnimationClip m_Clip;

		private AssetOperation m_ClipHandle;
	}

	public const string assetPath = "Config/StoryData/ast_storyAnimConfig.asset";

	[AzurConfigIgnore]
	public StoryAnimItem[] animItems;

	public Dictionary<VString4, string> pathDict;

	public void OnBeforeWrite()
	{
		pathDict = new Dictionary<VString4, string>();
		if (animItems == null)
		{
			return;
		}
		StoryAnimItem[] array = animItems;
		foreach (StoryAnimItem storyAnimItem in array)
		{
			if (storyAnimItem != null && storyAnimItem.path != null)
			{
				pathDict.set_Item(StoryAnimManager.GetKey(storyAnimItem.groupName, storyAnimItem.matchNum, storyAnimItem.aniName, storyAnimItem.lang), storyAnimItem.path);
			}
		}
	}
}
