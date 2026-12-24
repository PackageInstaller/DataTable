namespace CriWare
{
	[Obsolete("This feature is obsoleted. Estimation will not occur if SonicSYNC is enabled.")]
	public static class CriAtomExLatencyEstimator
	{
		public enum Status
		{
			Stop,
			Processing,
			Done,
			Error
		}

		public struct EstimatorInfo
		{
			public Status status;

			public uint estimated_latency;
		}

		public static void InitializeModule()
		{
			criAtomLatencyEstimator_Initialize_ANDROID();
		}

		public static void FinalizeModule()
		{
			criAtomLatencyEstimator_Finalize_ANDROID();
		}

		public static EstimatorInfo GetCurrentInfo()
		{
			return criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
		}

		[DllImport("cri_ware_unity")]
		private static extern void criAtomLatencyEstimator_Initialize_ANDROID();

		[DllImport("cri_ware_unity")]
		private static extern void criAtomLatencyEstimator_Finalize_ANDROID();

		[DllImport("cri_ware_unity")]
		private static extern EstimatorInfo criAtomLatencyEstimator_GetCurrentInfo_ANDROID();
	}
}
