using System;
using Azur.Perf;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class WorldItemEffectLoadPolicy
{
	public enum LoadMode
	{
		Sync,
		Async
	}

	public readonly struct Config
	{
		public LoadMode Mode { get; }

		public float PreloadDistance { get; }

		public float ReleaseDistance { get; }

		public bool IsAsync => Mode == LoadMode.Async;

		public Config(LoadMode mode, float preloadDistance = 0f, float releaseDistance = 0f)
		{
			Mode = mode;
			PreloadDistance = Mathf.Max(0f, preloadDistance);
			ReleaseDistance = Mathf.Max(PreloadDistance, releaseDistance);
		}

		public bool ShouldHoldPreload(float distance, bool alreadyHeld)
		{
			if (!IsAsync || distance < 0f)
			{
				return false;
			}
			return distance <= (alreadyHeld ? ReleaseDistance : PreloadDistance);
		}
	}

	private const float MEDIUM_PRELOAD_DISTANCE = 3f;

	private const float MEDIUM_RELEASE_DISTANCE = 5f;

	private const float HIGH_PRELOAD_DISTANCE = 5f;

	private const float HIGH_RELEASE_DISTANCE = 10f;

	private const float EXTREMELY_HIGH_PRELOAD_DISTANCE = 5f;

	private const float EXTREMELY_HIGH_RELEASE_DISTANCE = 10f;

	private static readonly Lazy<Config> s_Current = new Lazy<Config>(() => Get(RuntimePerf.memoryLevel));

	public static Config Current => s_Current.Value;

	public static Config Get(MemoryLevel level)
	{
		return level switch
		{
			MemoryLevel.ExtremelyLow => new Config(LoadMode.Sync), 
			MemoryLevel.Low => new Config(LoadMode.Sync), 
			MemoryLevel.Medium => new Config(LoadMode.Async, 3f, 5f), 
			MemoryLevel.High => new Config(LoadMode.Async, 5f, 10f), 
			MemoryLevel.ExtremelyHigh => new Config(LoadMode.Async, 5f, 10f), 
			_ => new Config(LoadMode.Sync), 
		};
	}
}
