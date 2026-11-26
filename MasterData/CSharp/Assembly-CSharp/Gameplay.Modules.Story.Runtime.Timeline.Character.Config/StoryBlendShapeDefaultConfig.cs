using System.Collections.Generic;

namespace Gameplay.Modules.Story.Runtime.Timeline.Character.Config;

public static class StoryBlendShapeDefaultConfig
{
	private static Dictionary<int, Dictionary<string, float>> s_MinValueDictionary;

	static StoryBlendShapeDefaultConfig()
	{
		s_MinValueDictionary = new Dictionary<int, Dictionary<string, float>>();
		int[] array = new int[3] { 103004, 112001, 104001 };
		foreach (int key in array)
		{
			s_MinValueDictionary.set_Item(key, new Dictionary<string, float> { { "mouth_daily", 100f } });
		}
	}

	public static float GetDefaultMinValue(int characterId, string blendShapeName)
	{
		if (s_MinValueDictionary.TryGetValue(characterId, out var value) && value.TryGetValue(blendShapeName, out var value2))
		{
			return value2;
		}
		return 0f;
	}

	public static Dictionary<string, float> GetDefaultMinValueDictionary(int characterId)
	{
		if (s_MinValueDictionary.TryGetValue(characterId, out var value))
		{
			return value;
		}
		return null;
	}
}
