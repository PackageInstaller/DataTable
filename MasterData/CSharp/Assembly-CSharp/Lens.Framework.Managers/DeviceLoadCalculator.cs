using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

internal static class DeviceLoadCalculator
{
	public const float LoadLimit = 0.7f;

	private static readonly Dictionary<int, float> s_fpsMultipliers = new Dictionary<int, float>
	{
		[1] = 0.8f,
		[2] = 1.1f,
		[3] = 1.6f
	};

	private const int k_ReferenceFpsLevel = 2;

	private static readonly Dictionary<string, Dictionary<int, float>> s_scoreTable = new Dictionary<string, Dictionary<int, float>>
	{
		["UnityQualityLevel"] = new Dictionary<int, float>
		{
			[1] = 10f,
			[2] = 20f,
			[3] = 30f
		},
		["ShadowQuality"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 10f
		},
		["ModelQuality"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 10f
		},
		["Antialiasing"] = new Dictionary<int, float>
		{
			[0] = 3f,
			[1] = 5f,
			[2] = 10f
		},
		["TextureQuality"] = new Dictionary<int, float>
		{
			[1] = 5f,
			[2] = 10f,
			[3] = 20f
		},
		["CharacterShadow"] = new Dictionary<int, float>
		{
			[2] = 5f,
			[3] = 8f
		},
		["GrassQuality"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 8f
		},
		["EffectQuality"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 8f
		},
		["AOI"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 8f
		},
		["Bloom"] = new Dictionary<int, float>
		{
			[1] = 3f,
			[2] = 5f,
			[3] = 8f
		}
	};

	private static readonly Dictionary<string, int> s_referenceLevels = new Dictionary<string, int>
	{
		["UnityQualityLevel"] = 2,
		["ShadowQuality"] = 2,
		["ModelQuality"] = 2,
		["Antialiasing"] = 1,
		["TextureQuality"] = 2,
		["CharacterShadow"] = 2,
		["GrassQuality"] = 2,
		["EffectQuality"] = 2,
		["AOI"] = 2,
		["Bloom"] = 2
	};

	private static int s_referenceFpsLevel = 2;

	private static readonly Dictionary<string, int> s_currentLevels = new Dictionary<string, int>();

	private static int s_currentFpsLevel = 2;

	public static void SetReference(Dictionary<string, string> settings)
	{
		if (settings == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> setting in settings)
		{
			if (setting.Key == "TargetFrameRate")
			{
				if (int.TryParse(setting.Value, out var result))
				{
					s_referenceFpsLevel = ((result >= 1 && result <= 3) ? result : 2);
				}
			}
			else if (s_referenceLevels.ContainsKey(setting.Key))
			{
				int result2;
				if (setting.Key == "Antialiasing")
				{
					result2 = ParseAntialiasingLevel(setting.Value);
				}
				else if (!int.TryParse(setting.Value, out result2))
				{
					continue;
				}
				s_referenceLevels.set_Item(setting.Key, result2);
			}
		}
	}

	public static void SetReferenceLevel(string key, int level)
	{
		if (key == "TargetFrameRate")
		{
			s_referenceFpsLevel = ((level >= 1 && level <= 3) ? level : 2);
		}
		else if (s_referenceLevels.ContainsKey(key))
		{
			s_referenceLevels.set_Item(key, (!(key == "Antialiasing")) ? level : ((level != 0) ? 1 : 0));
		}
	}

	public static void UpdateLevel(string key, string rawValue)
	{
		if (key == "TargetFrameRate")
		{
			if (int.TryParse(rawValue, out var result))
			{
				s_currentFpsLevel = ((result >= 1 && result <= 3) ? result : 2);
			}
		}
		else if (s_scoreTable.ContainsKey(key))
		{
			int result2;
			if (key == "Antialiasing")
			{
				result2 = ParseAntialiasingLevel(rawValue);
			}
			else if (!int.TryParse(rawValue, out result2))
			{
				return;
			}
			s_currentLevels.set_Item(key, result2);
		}
	}

	public static float CalculateLoadRatio()
	{
		float num = SumQualityScore(s_currentLevels, useReference: false);
		float num2 = SumQualityScore(null, useReference: true);
		float fpsMultiplier = GetFpsMultiplier(s_currentFpsLevel);
		float fpsMultiplier2 = GetFpsMultiplier(s_referenceFpsLevel);
		if (num2 <= 0f || fpsMultiplier2 <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp(num * fpsMultiplier / (num2 * fpsMultiplier2) * 0.7f, 0f, 1f);
	}

	public static float CalculateLoadRatio(Dictionary<string, string> settings)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		int num = -1;
		if (settings != null)
		{
			foreach (KeyValuePair<string, string> setting in settings)
			{
				if (setting.Key == "TargetFrameRate")
				{
					if (int.TryParse(setting.Value, out var result))
					{
						num = ((result >= 1 && result <= 3) ? result : 2);
					}
				}
				else if (s_scoreTable.ContainsKey(setting.Key))
				{
					int result2;
					if (setting.Key == "Antialiasing")
					{
						result2 = ParseAntialiasingLevel(setting.Value);
					}
					else if (!int.TryParse(setting.Value, out result2))
					{
						continue;
					}
					dictionary.set_Item(setting.Key, result2);
				}
			}
		}
		float num2 = SumQualityScoreWithOverride(dictionary);
		float num3 = SumQualityScore(null, useReference: true);
		float fpsMultiplier = GetFpsMultiplier((num >= 0) ? num : s_currentFpsLevel);
		float fpsMultiplier2 = GetFpsMultiplier(s_referenceFpsLevel);
		if (num3 <= 0f || fpsMultiplier2 <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp(num2 * fpsMultiplier / (num3 * fpsMultiplier2) * 0.7f, 0f, 1f);
	}

	private static float SumQualityScore(Dictionary<string, int> levels, bool useReference)
	{
		float num = 0f;
		foreach (KeyValuePair<string, Dictionary<int, float>> item in s_scoreTable)
		{
			if (useReference || levels == null || !levels.TryGetValue(item.Key, out var value))
			{
				s_referenceLevels.TryGetValue(item.Key, out value);
			}
			num += LookupScore(item.Value, value);
		}
		return num;
	}

	private static float SumQualityScoreWithOverride(Dictionary<string, int> overrideLevels)
	{
		float num = 0f;
		foreach (KeyValuePair<string, Dictionary<int, float>> item in s_scoreTable)
		{
			if (!overrideLevels.TryGetValue(item.Key, out var value) && !s_currentLevels.TryGetValue(item.Key, out value))
			{
				s_referenceLevels.TryGetValue(item.Key, out value);
			}
			num += LookupScore(item.Value, value);
		}
		return num;
	}

	private static float LookupScore(Dictionary<int, float> table, int level)
	{
		if (table.TryGetValue(level, out var value))
		{
			return value;
		}
		float result = 0f;
		int num = int.MaxValue;
		foreach (KeyValuePair<int, float> item in table)
		{
			int num2 = Mathf.Abs(item.Key - level);
			if (num2 < num)
			{
				num = num2;
				result = item.Value;
			}
		}
		return result;
	}

	private static float GetFpsMultiplier(int level)
	{
		if (s_fpsMultipliers.TryGetValue(level, out var value))
		{
			return value;
		}
		float result = 1.1f;
		int num = int.MaxValue;
		foreach (KeyValuePair<int, float> s_fpsMultiplier in s_fpsMultipliers)
		{
			int num2 = Mathf.Abs(s_fpsMultiplier.Key - level);
			if (num2 < num)
			{
				num = num2;
				result = s_fpsMultiplier.Value;
			}
		}
		return result;
	}

	private static int ParseAntialiasingLevel(string rawValue)
	{
		if (int.TryParse(rawValue, out var result))
		{
			if (result != 0)
			{
				return result;
			}
			return 0;
		}
		if (string.IsNullOrEmpty(rawValue))
		{
			return 0;
		}
		switch (rawValue.ToLowerInvariant())
		{
		default:
			return 1;
		case "off":
		case "none":
		case "0":
			return 0;
		}
	}
}
