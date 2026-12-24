namespace VGame.ModelView.Profile.PlatformPerformance
{
	public abstract class SuperResolutionAlgorithmBase : ISuperResolutionAlgorithm
	{
		public abstract SuperResolutionAlgorithmId Id { get; }

		public abstract string Name { get; }

		public abstract int Priority { get; }

		public abstract SuperResolutionAlgorithmMetadata Metadata { get; }

		public abstract bool IsEnvironmentSupported(out SuperResolutionFailureReason reason);

		public abstract bool TryActivate(Camera camera, UniversalAdditionalCameraData cameraData, in SuperResolutionDetailData detail, out SuperResolutionFailureReason reason);

		public abstract void Deactivate(UniversalAdditionalCameraData cameraDataOwner);
	}
}
