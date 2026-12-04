using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public static class DeviceQualityGrader
{
	private sealed class PlatformGradeRule : IDeviceGradeRule
	{
		public string Name => "PlatformGradeRule";

		public GameRender.LODLevel? Evaluate(in DeviceProfile profile)
		{
			return null;
		}

		GameRender.LODLevel? IDeviceGradeRule.Evaluate(in DeviceProfile profile)
		{
			return Evaluate(in profile);
		}
	}

	private sealed class ModelOverrideRule : IDeviceGradeRule
	{
		internal static IReadOnlyDictionary<string, GameRender.LODLevel> overrides;

		public string Name => "ModelOverrideRule";

		public GameRender.LODLevel? Evaluate(in DeviceProfile profile)
		{
			if (overrides != null && overrides.TryGetValue(profile.deviceModel, out var value))
			{
				return value;
			}
			return null;
		}

		GameRender.LODLevel? IDeviceGradeRule.Evaluate(in DeviceProfile profile)
		{
			return Evaluate(in profile);
		}
	}

	private sealed class MemoryHeuristicRule : IDeviceGradeRule
	{
		private const int AndroidHighMemoryMB = 7500;

		private const int AndroidMediumMemoryMB = 3500;

		private const int IosHighMemoryMB = 5500;

		private const int IosMediumMemoryMB = 2500;

		public string Name => "MemoryHeuristicRule";

		public GameRender.LODLevel? Evaluate(in DeviceProfile profile)
		{
			int num;
			int num2;
			switch (profile.platform)
			{
			case RuntimePlatform.Android:
				num = 7500;
				num2 = 3500;
				break;
			case RuntimePlatform.IPhonePlayer:
				num = 5500;
				num2 = 2500;
				break;
			default:
				return null;
			}
			if (profile.systemMemoryMB <= 0)
			{
				return null;
			}
			if (profile.systemMemoryMB >= num)
			{
				return GameRender.LODLevel.High;
			}
			return (profile.systemMemoryMB >= num2) ? GameRender.LODLevel.Medium : GameRender.LODLevel.Low;
		}

		GameRender.LODLevel? IDeviceGradeRule.Evaluate(in DeviceProfile profile)
		{
			return Evaluate(in profile);
		}
	}

	private static readonly List<IDeviceGradeRule> rules = CreateDefaultRules();

	private static DeviceProfile? cachedProfile;

	private static List<IDeviceGradeRule> CreateDefaultRules()
	{
		return new List<IDeviceGradeRule>
		{
			new PlatformGradeRule(),
			new ModelOverrideRule(),
			new MemoryHeuristicRule()
		};
	}

	public static void InsertRule(int index, IDeviceGradeRule rule)
	{
		rules.Insert(Mathf.Clamp(index, 0, rules.Count), rule);
	}

	public static void AddRule(IDeviceGradeRule rule)
	{
		rules.Add(rule);
	}

	public static void SetModelOverrides(IReadOnlyDictionary<string, GameRender.LODLevel> overrides)
	{
		ModelOverrideRule.overrides = overrides;
	}

	public static GameRender.LODLevel Evaluate(GameRender.LODLevel fallback)
	{
		DeviceProfile valueOrDefault = cachedProfile.GetValueOrDefault();
		if (!cachedProfile.HasValue)
		{
			valueOrDefault = DeviceProfile.Capture();
			cachedProfile = valueOrDefault;
		}
		DeviceProfile profile = cachedProfile.Value;
		for (int i = 0; i < rules.Count; i++)
		{
			IDeviceGradeRule deviceGradeRule = rules.get_Item(i);
			GameRender.LODLevel? lODLevel;
			try
			{
				lODLevel = deviceGradeRule.Evaluate(in profile);
			}
			catch (Exception arg)
			{
				LogGame.LogError(string.Format("[{0}]rule '{1}' failed: {2}", "DeviceQualityGrader", deviceGradeRule.Name, arg));
				continue;
			}
			if (lODLevel.HasValue)
			{
				return lODLevel.Value;
			}
		}
		return fallback;
	}
}
