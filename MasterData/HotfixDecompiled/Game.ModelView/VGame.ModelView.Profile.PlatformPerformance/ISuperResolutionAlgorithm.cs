namespace VGame.ModelView.Profile.PlatformPerformance
{
	public interface ISuperResolutionAlgorithm
	{
		SuperResolutionAlgorithmId Id { get; }

		string Name { get; }

		int Priority { get; }

		SuperResolutionAlgorithmMetadata Metadata { get; }

		bool IsEnvironmentSupported(out SuperResolutionFailureReason reason);

		bool TryActivate(Camera camera, UniversalAdditionalCameraData cameraData, in SuperResolutionDetailData detail, out SuperResolutionFailureReason reason);

		void Deactivate(UniversalAdditionalCameraData cameraDataOwner);
	}
}
