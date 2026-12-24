namespace VGame.ModelView.Profile.PlatformPerformance
{
	public readonly struct SuperResolutionAlgorithmMetadataList
	{
		private readonly SuperResolutionAlgorithmMetadata[] _items;

		public readonly int Count;

		public SuperResolutionAlgorithmMetadata this[int index] => _items[index];

		internal SuperResolutionAlgorithmMetadataList(SuperResolutionAlgorithmMetadata[] items, int count)
		{
			_items = items;
			Count = count;
		}
	}
}
