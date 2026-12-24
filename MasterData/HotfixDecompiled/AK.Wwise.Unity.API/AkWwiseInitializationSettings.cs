public class AkWwiseInitializationSettings : AkCommonPlatformSettings
{
	public abstract class PlatformSettings : AkCommonPlatformSettings
	{
		[HideInInspector]
		[SerializeField]
		private List<string> IgnorePropertyNameList = new List<string>();

		[HideInInspector]
		[SerializeField]
		private List<string> GlobalPropertyNameList = new List<string>();

		private HashSet<string> _GlobalPropertyHashSet;

		public HashSet<string> GlobalPropertyHashSet
		{
			get
			{
				if (_GlobalPropertyHashSet == null)
				{
					_GlobalPropertyHashSet = new HashSet<string>(GlobalPropertyNameList);
				}
				return _GlobalPropertyHashSet;
			}
			set
			{
				_GlobalPropertyHashSet = value;
			}
		}

		public void IgnorePropertyValue(string propertyPath)
		{
			if (!IsPropertyIgnored(propertyPath))
			{
				IgnorePropertyNameList.Add(propertyPath);
				SetUseGlobalPropertyValue(propertyPath, use: false);
			}
		}

		public bool IsPropertyIgnored(string propertyPath)
		{
			return IgnorePropertyNameList.Contains(propertyPath);
		}

		protected PlatformSettings()
		{
			SetGlobalPropertyValues(AllGlobalValues);
		}

		public void SetUseGlobalPropertyValue(string propertyPath, bool use)
		{
			if (IsUsingGlobalPropertyValue(propertyPath) != use)
			{
				if (use)
				{
					GlobalPropertyNameList.Add(propertyPath);
				}
				else
				{
					GlobalPropertyNameList.Remove(propertyPath);
				}
				_GlobalPropertyHashSet = null;
			}
		}

		public void SetGlobalPropertyValues(IEnumerable enumerable)
		{
			foreach (object item in enumerable)
			{
				string text = item as string;
				if (!IsUsingGlobalPropertyValue(text))
				{
					GlobalPropertyNameList.Add(text);
				}
			}
		}

		private bool IsUsingGlobalPropertyValue(string propertyPath)
		{
			return GlobalPropertyNameList.Contains(propertyPath);
		}
	}

	public class CommonPlatformSettings : PlatformSettings
	{
		[HideInInspector]
		public AkCommonUserSettings UserSettings;

		[HideInInspector]
		public AkCommonAdvancedSettings AdvancedSettings;

		[HideInInspector]
		public AkCommonCommSettings CommsSettings;

		protected override AkCommonUserSettings GetUserSettings()
		{
			return UserSettings;
		}

		protected override AkCommonAdvancedSettings GetAdvancedSettings()
		{
			return AdvancedSettings;
		}

		protected override AkCommonCommSettings GetCommsSettings()
		{
			return CommsSettings;
		}
	}

	[HideInInspector]
	public List<string> PlatformSettingsNameList = new List<string>();

	[HideInInspector]
	public List<PlatformSettings> PlatformSettingsList = new List<PlatformSettings>();

	[HideInInspector]
	public List<string> InvalidReferencePlatforms = new List<string>();

	[HideInInspector]
	public AkCommonUserSettings UserSettings = new AkCommonUserSettings();

	[HideInInspector]
	public AkCommonAdvancedSettings AdvancedSettings = new AkCommonAdvancedSettings();

	[HideInInspector]
	public AkCommonCommSettings CommsSettings = new AkCommonCommSettings();

	private static readonly string[] AllGlobalValues = new string[52]
	{
		"UserSettings.m_BasePath", "UserSettings.m_StartupLanguage", "UserSettings.m_EngineLogging", "UserSettings.m_DefaultScalingFactor", "UserSettings.m_MaximumNumberOfPositioningPaths", "UserSettings.m_MemoryCutoffThreshold", "UserSettings.m_CommandQueueSize", "UserSettings.m_SamplesPerFrame", "UserSettings.m_MainOutputSettings.m_AudioDeviceShareset", "UserSettings.m_MainOutputSettings.m_DeviceID",
		"UserSettings.m_MainOutputSettings.m_PanningRule", "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelConfigType", "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_ChannelMask", "UserSettings.m_MainOutputSettings.m_ChannelConfig.m_NumberOfChannels", "UserSettings.m_StreamingLookAheadRatio", "UserSettings.m_SampleRate", "UserSettings.m_NumberOfRefillsInVoice", "UserSettings.m_SpatialAudioSettings.m_MaxSoundPropagationDepth", "UserSettings.m_SpatialAudioSettings.m_MovementThreshold", "UserSettings.m_SpatialAudioSettings.m_NumberOfPrimaryRays",
		"UserSettings.m_SpatialAudioSettings.m_MaxReflectionOrder", "UserSettings.m_SpatialAudioSettings.m_MaxDiffractionOrder", "UserSettings.m_SpatialAudioSettings.m_DiffractionOnReflectionsOrder", "UserSettings.m_SpatialAudioSettings.m_MaxEmitterRoomAuxSends", "UserSettings.m_SpatialAudioSettings.m_MaxPathLength", "UserSettings.m_SpatialAudioSettings.m_CPULimitPercentage", "UserSettings.m_SpatialAudioSettings.m_EnableGeometricDiffractionAndTransmission", "UserSettings.m_SpatialAudioSettings.m_CalcEmitterVirtualPosition", "UserSettings.m_SpatialAudioSettings.m_LoadBalancingSpread", "CommsSettings.m_PoolSize",
		"CommsSettings.m_DiscoveryBroadcastPort", "CommsSettings.m_CommandPort", "CommsSettings.m_InitializeSystemComms", "CommsSettings.m_NetworkName", "AdvancedSettings.m_IOMemorySize", "AdvancedSettings.m_TargetAutoStreamBufferLengthMs", "AdvancedSettings.m_UseStreamCache", "AdvancedSettings.m_MaximumPinnedBytesInCache", "AdvancedSettings.m_EnableGameSyncPreparation", "AdvancedSettings.m_ContinuousPlaybackLookAhead",
		"AdvancedSettings.m_MonitorQueuePoolSize", "AdvancedSettings.m_MaximumHardwareTimeoutMs", "AdvancedSettings.m_SpatialAudioSettings.m_DiffractionShadowAttenuationFactor", "AdvancedSettings.m_SpatialAudioSettings.m_DiffractionShadowDegrees", "AdvancedSettings.m_SuspendAudioDuringFocusLoss", "AdvancedSettings.m_RenderDuringFocusLoss", "AdvancedSettings.m_SoundBankPersistentDataPath", "AdvancedSettings.m_DebugOutOfRangeCheckEnabled", "AdvancedSettings.m_DebugOutOfRangeLimit", "AdvancedSettings.m_MemoryAllocationSizeLimit",
		"AdvancedSettings.m_MemoryDebugLevel", "AdvancedSettings.m_MemorySpanCount"
	};

	private static AkWwiseInitializationSettings m_Instance = null;

	private static AkBasePlatformSettings m_ActivePlatformSettings = null;

	public bool IsValid => PlatformSettingsNameList.Count == PlatformSettingsList.Count;

	public int Count => PlatformSettingsList.Count;

	public static AkWwiseInitializationSettings Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = ScriptableObject.CreateInstance<AkWwiseInitializationSettings>();
				UnityEngine.Debug.LogWarning("WwiseUnity: No platform specific settings were created. Default initialization settings will be used.");
			}
			return m_Instance;
		}
	}

	public static AkBasePlatformSettings ActivePlatformSettings
	{
		get
		{
			if (m_ActivePlatformSettings == null)
			{
				m_ActivePlatformSettings = GetPlatformSettings(AkBasePathGetter.GetPlatformName());
			}
			return m_ActivePlatformSettings;
		}
	}

	protected override AkCommonUserSettings GetUserSettings()
	{
		return UserSettings;
	}

	protected override AkCommonAdvancedSettings GetAdvancedSettings()
	{
		return AdvancedSettings;
	}

	protected override AkCommonCommSettings GetCommsSettings()
	{
		return CommsSettings;
	}

	public void ResetSoundEngine(bool _)
	{
		AkSoundEngineInitialization.Instance.ResetSoundEngine();
	}

	private static AkBasePlatformSettings GetPlatformSettings(string platformName)
	{
		AkWwiseInitializationSettings instance = Instance;
		if (!instance.IsValid)
		{
			return instance;
		}
		for (int i = 0; i < instance.Count; i++)
		{
			PlatformSettings platformSettings = instance.PlatformSettingsList[i];
			if ((bool)platformSettings && string.Equals(platformName, instance.PlatformSettingsNameList[i], StringComparison.OrdinalIgnoreCase))
			{
				return platformSettings;
			}
		}
		UnityEngine.Debug.LogWarning("WwiseUnity: Platform specific settings cannot be found for <" + platformName + ">. Using global settings.");
		return instance;
	}

	private void OnEnable()
	{
		if (m_Instance == null)
		{
			m_Instance = this;
		}
		else if (m_Instance != this)
		{
			UnityEngine.Debug.LogWarning("WwiseUnity: There are multiple AkWwiseInitializationSettings objects instantiated; only one will be used.");
		}
	}
}
