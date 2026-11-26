using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Story;

public class StoryFragmentConfigAsset : StoryConfigBaseAsset
{
	[Serializable]
	public class FragmentConfigData
	{
		public int fragmentId;

		public bool isBlackScreenFadeIn = true;

		public bool isBlackScreenFadeOut = true;
	}

	public List<FragmentConfigData> configs = new List<FragmentConfigData>();

	public FragmentConfigData Get(int fragmentId)
	{
		for (int i = 0; i < configs.Count; i++)
		{
			if (configs.get_Item(i) != null && configs.get_Item(i).fragmentId == fragmentId)
			{
				return configs.get_Item(i);
			}
		}
		return null;
	}
}
