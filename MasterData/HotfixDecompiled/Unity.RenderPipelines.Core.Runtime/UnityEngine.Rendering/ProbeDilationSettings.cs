namespace UnityEngine.Rendering
{
	[Serializable]
	internal struct ProbeDilationSettings
	{
		public bool enableDilation;

		public float dilationDistance;

		public float dilationValidityThreshold;

		public int dilationIterations;

		public bool squaredDistWeighting;

		internal void SetDefaults()
		{
			if (WrappersManagerImpl.IsPatched(1142))
			{
				WrappersManagerImpl.GetPatch(1142).__Gen_Wrap_364(ref this);
				return;
			}
			enableDilation = true;
			dilationDistance = 1f;
			dilationValidityThreshold = 0.25f;
			dilationIterations = 1;
			squaredDistWeighting = true;
		}

		internal void UpgradeFromTo(ProbeVolumeBakingProcessSettings.SettingsVersion from, ProbeVolumeBakingProcessSettings.SettingsVersion to)
		{
			if (WrappersManagerImpl.IsPatched(1143))
			{
				WrappersManagerImpl.GetPatch(1143).__Gen_Wrap_365(ref this, from, to);
			}
		}
	}
}
