public abstract class AkCommonPlatformSettings : AkBasePlatformSettings
{
	public override AkInitializationSettings AkInitializationSettings
	{
		get
		{
			AkInitializationSettings akInitializationSettings = base.AkInitializationSettings;
			AkCommonUserSettings userSettings = GetUserSettings();
			userSettings.CopyTo(akInitializationSettings.deviceSettings);
			userSettings.CopyTo(akInitializationSettings.streamMgrSettings);
			userSettings.CopyTo(akInitializationSettings.initSettings);
			userSettings.CopyTo(akInitializationSettings.platformSettings);
			userSettings.CopyTo(akInitializationSettings.musicSettings);
			userSettings.CopyTo(akInitializationSettings.unityPlatformSpecificSettings);
			AkCommonAdvancedSettings advancedSettings = GetAdvancedSettings();
			advancedSettings.CopyTo(akInitializationSettings.deviceSettings);
			advancedSettings.CopyTo(akInitializationSettings.initSettings);
			advancedSettings.CopyTo(akInitializationSettings.platformSettings);
			advancedSettings.CopyTo(akInitializationSettings.unityPlatformSpecificSettings);
			akInitializationSettings.uMemAllocationSizeLimit = advancedSettings.m_MemoryAllocationSizeLimit;
			akInitializationSettings.uMemDebugLevel = advancedSettings.m_MemoryDebugLevel;
			akInitializationSettings.uMemSpanCount = (uint)advancedSettings.m_MemorySpanCount;
			return akInitializationSettings;
		}
	}

	public override AkSpatialAudioInitSettings AkSpatialAudioInitSettings
	{
		get
		{
			AkSpatialAudioInitSettings akSpatialAudioInitSettings = base.AkSpatialAudioInitSettings;
			GetUserSettings().CopyTo(akSpatialAudioInitSettings);
			return akSpatialAudioInitSettings;
		}
	}

	public override AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings => new AkCallbackManager.InitializationSettings
	{
		IsLoggingEnabled = GetUserSettings().m_EngineLogging
	};

	public override string InitialLanguage => GetUserSettings().m_StartupLanguage;

	public override bool LoadBanksAsynchronously => GetAdvancedSettings().m_LoadBankAsynchronously;

	public override string SoundBankPersistentDataPath => GetAdvancedSettings().m_SoundBankPersistentDataPath;

	public override bool SuspendAudioDuringFocusLoss => GetAdvancedSettings().m_SuspendAudioDuringFocusLoss;

	public override bool RenderDuringFocusLoss => GetAdvancedSettings().m_RenderDuringFocusLoss;

	public override string SoundbankPath => GetUserSettings().m_BasePath;

	public override uint MemoryAllocationSizeLimit => GetAdvancedSettings().m_MemoryAllocationSizeLimit;

	public override uint MemoryDebugLevel => GetAdvancedSettings().m_MemoryDebugLevel;

	public override float DefaultScalingFactor => GetUserSettings().m_DefaultScalingFactor;

	public override AkCommunicationSettings AkCommunicationSettings
	{
		get
		{
			AkCommunicationSettings akCommunicationSettings = base.AkCommunicationSettings;
			GetCommsSettings().CopyTo(akCommunicationSettings);
			return akCommunicationSettings;
		}
	}

	protected abstract AkCommonUserSettings GetUserSettings();

	protected abstract AkCommonAdvancedSettings GetAdvancedSettings();

	protected abstract AkCommonCommSettings GetCommsSettings();
}
