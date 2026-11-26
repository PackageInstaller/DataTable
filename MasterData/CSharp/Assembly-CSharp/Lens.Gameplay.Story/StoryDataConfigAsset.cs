using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryDataConfigAsset : ScriptableObject
{
	public StoryConfigBaseAsset[] configs;

	public T GetConfig<T>() where T : StoryConfigBaseAsset
	{
		if (configs != null)
		{
			for (int i = 0; i < configs.Length; i++)
			{
				if (configs[i] is T result)
				{
					return result;
				}
			}
		}
		return null;
	}
}
