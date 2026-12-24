public class AkSoundEngineInitialization
{
	public delegate void InitializationDelegate();

	public delegate void TerminationDelegate();

	protected static AkSoundEngineInitialization m_Instance;

	public InitializationDelegate initializationDelegate;

	public TerminationDelegate terminationDelegate;

	public static AkSoundEngineInitialization Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new AkSoundEngineInitialization();
			}
			return m_Instance;
		}
	}

	public bool InitializeSoundEngine()
	{
		UnityEngine.Debug.LogFormat("WwiseUnity: Wwise(R) SDK Version {0}.", AkSoundEngine.WwiseVersion);
		AkBasePlatformSettings activePlatformSettings = AkWwiseInitializationSettings.ActivePlatformSettings;
		AKRESULT aKRESULT = AkSoundEngine.Init(activePlatformSettings.AkInitializationSettings);
		if (aKRESULT != AKRESULT.AK_Success)
		{
			UnityEngine.Debug.LogError($"WwiseUnity: Failed to initialize the sound engine. Reason: {aKRESULT}");
			AkSoundEngine.Term();
			return false;
		}
		if (AkSoundEngine.InitSpatialAudio(activePlatformSettings.AkSpatialAudioInitSettings) != AKRESULT.AK_Success)
		{
			UnityEngine.Debug.LogWarning("WwiseUnity: Failed to initialize spatial audio.");
		}
		AkSoundEngine.InitCommunication(activePlatformSettings.AkCommunicationSettings);
		AkBasePathGetter akBasePathGetter = AkBasePathGetter.Get();
		string soundBankBasePath = akBasePathGetter.SoundBankBasePath;
		if (string.IsNullOrEmpty(soundBankBasePath))
		{
			UnityEngine.Debug.LogError("WwiseUnity: Couldn't find SoundBanks base path. Terminating sound engine.");
			AkSoundEngine.Term();
			return false;
		}
		string persistentDataPath = akBasePathGetter.PersistentDataPath;
		bool flag = !(soundBankBasePath == persistentDataPath);
		bool flag2 = true;
		if (flag)
		{
			AkSoundEngine.SetBasePath(soundBankBasePath);
			_ = 1;
		}
		if (flag2 && !string.IsNullOrEmpty(persistentDataPath))
		{
			AkSoundEngine.AddBasePath(persistentDataPath);
		}
		string decodedBankFullPath = akBasePathGetter.DecodedBankFullPath;
		if (!string.IsNullOrEmpty(decodedBankFullPath))
		{
			AkSoundEngine.SetDecodedBankPath(decodedBankFullPath);
			AkSoundEngine.AddBasePath(decodedBankFullPath);
		}
		AkSoundEngine.SetCurrentLanguage(activePlatformSettings.InitialLanguage);
		AkCallbackManager.Init(activePlatformSettings.CallbackManagerInitializationSettings);
		UnityEngine.Debug.Log("WwiseUnity: Sound engine initialized successfully.");
		LoadInitBank();
		initializationDelegate?.Invoke();
		return true;
	}

	protected virtual void LoadInitBank()
	{
		AkBankManager.LoadInitBank();
	}

	protected virtual void ClearBanks()
	{
		AkSoundEngine.ClearBanks();
	}

	protected virtual void ResetBanks()
	{
		AkBankManager.Reset();
	}

	public bool ResetSoundEngine(bool isInPlayMode)
	{
		if (isInPlayMode)
		{
			ClearBanks();
			LoadInitBank();
		}
		AkCallbackManager.Init(AkWwiseInitializationSettings.ActivePlatformSettings.CallbackManagerInitializationSettings);
		return true;
	}

	public bool ShouldKeepSoundEngineEnabled()
	{
		return false;
	}

	public void ResetSoundEngine()
	{
		TerminateSoundEngine(forceReset: true);
		if (ShouldKeepSoundEngineEnabled())
		{
			ResetSoundEngine(isInPlayMode: true);
			InitializeSoundEngine();
		}
	}

	public void TerminateSoundEngine()
	{
		TerminateSoundEngine(forceReset: false);
	}

	private void TerminateSoundEngine(bool forceReset)
	{
		if (AkSoundEngine.IsInitialized() && (!ShouldKeepSoundEngineEnabled() || forceReset))
		{
			AkSoundEngine.SetOfflineRendering(in_bEnableOfflineRendering: false);
			AkSoundEngine.StopAll();
			terminationDelegate?.Invoke();
			AkSoundEngine.UnregisterAllGameObjects();
			ClearBanks();
			AkCallbackManager.PostCallbacks();
			AkCallbackManager.Term();
			AkSoundEngine.Term();
			ResetBanks();
			UnityEngine.Debug.Log("WwiseUnity: Sound engine terminated successfully.");
		}
	}
}
