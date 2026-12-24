namespace VGame.ModelView.Profile.PlatformPerformance
{
	public readonly struct SuperResolutionAlgorithmMetadata(SuperResolutionAlgorithmId id, string displayName, int inspectorOrder, SuperResolutionDetailBindingList bindings)
	{
		public readonly SuperResolutionAlgorithmId Id = id;

		public readonly string DisplayName = displayName;

		public readonly int InspectorOrder = inspectorOrder;

		public readonly SuperResolutionDetailBindingList Bindings = bindings;
	}
}
