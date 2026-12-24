namespace UnityEngine.Rendering
{
	[Serializable]
	internal struct ProbeVolumeBakingProcessSettings
	{
		internal enum SettingsVersion
		{
			Initial = 0,
			ThreadedVirtualOffset = 1,
			Max = 2,
			Current = ThreadedVirtualOffset
		}

		[SerializeField]
		private SettingsVersion m_Version;

		public ProbeDilationSettings dilationSettings;

		public VirtualOffsetSettings virtualOffsetSettings;

		internal static ProbeVolumeBakingProcessSettings Default
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1146))
				{
					return WrappersManagerImpl.GetPatch(1146).__Gen_Wrap_369();
				}
				ProbeVolumeBakingProcessSettings result = default;
				result.SetDefaults();
				return result;
			}
		}

		internal ProbeVolumeBakingProcessSettings(ProbeDilationSettings dilationSettings, VirtualOffsetSettings virtualOffsetSettings)
		{
			m_Version = SettingsVersion.ThreadedVirtualOffset;
			this.dilationSettings = dilationSettings;
			this.virtualOffsetSettings = virtualOffsetSettings;
		}

		internal void SetDefaults()
		{
			if (WrappersManagerImpl.IsPatched(1147))
			{
				WrappersManagerImpl.GetPatch(1147).__Gen_Wrap_368(ref this);
				return;
			}
			m_Version = SettingsVersion.ThreadedVirtualOffset;
			dilationSettings.SetDefaults();
			virtualOffsetSettings.SetDefaults();
		}

		internal void Upgrade()
		{
			if (WrappersManagerImpl.IsPatched(1148))
			{
				WrappersManagerImpl.GetPatch(1148).__Gen_Wrap_368(ref this);
			}
			else if (m_Version != SettingsVersion.ThreadedVirtualOffset)
			{
				dilationSettings.UpgradeFromTo(m_Version, SettingsVersion.ThreadedVirtualOffset);
				virtualOffsetSettings.UpgradeFromTo(m_Version, SettingsVersion.ThreadedVirtualOffset);
				m_Version = SettingsVersion.ThreadedVirtualOffset;
			}
		}
	}
}
