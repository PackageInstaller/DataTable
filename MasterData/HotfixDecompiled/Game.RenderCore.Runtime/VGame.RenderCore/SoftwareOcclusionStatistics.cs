namespace VGame.RenderCore
{
	public struct SoftwareOcclusionStatistics
	{
		public int SelectedOccluders;

		public int SelectedTriangles;

		public int RendererOccludeeCount;

		public int InstanceOccludeeCount;

		public int FrustumCandidateCount;

		public int OccludedRendererCount;

		public int OccludedInstanceCount;

		public int JobSubmissionCount;

		public int PendingJobCompletionCount;

		public int DiscardedPendingResultCount;

		public int NoValidResultCount;

		public int ResourceRebuildCount;

		public int LastResultAgeFrames;

		public int IncompleteJobCount;

		public int HistoryInvalidationCount;

		public int SynchronousFallbackCount;
	}
}
