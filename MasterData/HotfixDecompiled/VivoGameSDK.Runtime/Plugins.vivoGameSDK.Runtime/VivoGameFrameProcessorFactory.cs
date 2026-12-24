namespace Plugins.vivoGameSDK.Runtime
{
	public static class VivoGameFrameProcessorFactory
	{
		private static readonly Dictionary<int, Func<IVivoGameFrameProcessor>> ProcessorFactories = new Dictionary<int, Func<IVivoGameFrameProcessor>>
		{
			{
				1,
				() => new VivoGameFrameProcessorQV1()
			},
			{
				2,
				() => new VivoGameFrameProcessorQV2()
			}
		};

		public static IVivoGameFrameProcessor CreateProcessor(int sdkVersion)
		{
			if (!VivoGameBridge.IsVulkan && sdkVersion == 1)
			{
				UnityEngine.Debug.LogError("[VivoSDK] QV1 legacy path is not supported on GLES backend. Either switch to Vulkan backend or ensure device reports sdkVersion=2.");
				return null;
			}
			if (ProcessorFactories.TryGetValue(sdkVersion, out var value))
			{
				IVivoGameFrameProcessor vivoGameFrameProcessor = value();
				if (vivoGameFrameProcessor is VivoGameFrameProcessorBase vivoGameFrameProcessorBase)
				{
					UnityEngine.Debug.Log("VivoGameDemoLog: Initializing resources for processor: " + GetProcessorDescription(sdkVersion));
					vivoGameFrameProcessorBase.InitializeResources();
					return vivoGameFrameProcessor;
				}
				UnityEngine.Debug.LogWarning($"VivoGameDemoLog: Processor for SDK version {sdkVersion} does not inherit from VivoGameFrameProcessorBase. " + "Resource initialization may not be handled properly.");
				return vivoGameFrameProcessor;
			}
			throw new NotSupportedException($"VivoGameDemoLog: SDK version {sdkVersion} is not supported. " + "Supported versions: " + string.Join(", ", ProcessorFactories.Keys));
		}

		public static void RegisterProcessor(int sdkVersion, Func<IVivoGameFrameProcessor> factory)
		{
			ProcessorFactories[sdkVersion] = factory ?? throw new ArgumentNullException("factory");
		}

		public static bool IsVersionSupported(int sdkVersion)
		{
			return ProcessorFactories.ContainsKey(sdkVersion);
		}

		public static IReadOnlyList<int> GetSupportedVersions()
		{
			return new List<int>(ProcessorFactories.Keys).AsReadOnly();
		}

		public static bool UnregisterProcessor(int sdkVersion)
		{
			return ProcessorFactories.Remove(sdkVersion);
		}

		public static void ClearAllProcessors()
		{
			ProcessorFactories.Clear();
		}

		public static string GetProcessorDescription(int sdkVersion)
		{
			return sdkVersion switch
			{
				1 => "VivoGameFrameProcessorQV1 - QV1版本处理器", 
				2 => "VivoGameFrameProcessorQV2 - QV2版本处理器", 
				_ => $"未知处理器版本: {sdkVersion}", 
			};
		}
	}
}
