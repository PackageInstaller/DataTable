namespace Patch
{
	internal sealed class VGameAkSoundEngineInitialization : AkSoundEngineInitialization
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Install()
		{
			if (WrappersManagerImpl.IsPatched(915))
			{
				WrappersManagerImpl.GetPatch(915).__Gen_Wrap_17();
			}
			else if (!(AkSoundEngineInitialization.m_Instance is VGameAkSoundEngineInitialization))
			{
				VGameAkSoundEngineInitialization vGameAkSoundEngineInitialization = new VGameAkSoundEngineInitialization();
				if (AkSoundEngineInitialization.m_Instance != null)
				{
					vGameAkSoundEngineInitialization.initializationDelegate = AkSoundEngineInitialization.m_Instance.initializationDelegate;
					vGameAkSoundEngineInitialization.terminationDelegate = AkSoundEngineInitialization.m_Instance.terminationDelegate;
				}
				AkSoundEngineInitialization.m_Instance = vGameAkSoundEngineInitialization;
			}
		}

		protected override void LoadInitBank()
		{
			if (WrappersManagerImpl.IsPatched(916))
			{
				WrappersManagerImpl.GetPatch(916).__Gen_Wrap_4(this);
				return;
			}
			WwisePatchBasePath.RegisterBeforeInitBank();
			base.LoadInitBank();
		}

		protected override void ClearBanks()
		{
			if (WrappersManagerImpl.IsPatched(917))
			{
				WrappersManagerImpl.GetPatch(917).__Gen_Wrap_4(this);
				return;
			}
			AkSoundEngine.RenderAudio();
			base.ClearBanks();
			AkSoundEngine.UnloadAllFilePackages();
		}

		public void <>iFixBaseProxy_LoadInitBank()
		{
			base.LoadInitBank();
		}

		public void <>iFixBaseProxy_ClearBanks()
		{
			base.ClearBanks();
		}
	}
}
