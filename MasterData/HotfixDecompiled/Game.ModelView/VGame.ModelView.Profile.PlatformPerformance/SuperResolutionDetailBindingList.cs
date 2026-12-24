namespace VGame.ModelView.Profile.PlatformPerformance
{
	public readonly struct SuperResolutionDetailBindingList
	{
		private readonly SuperResolutionDetailBinding[] _items;

		public readonly int Count;

		public SuperResolutionDetailBinding this[int index] => _items[index];

		internal SuperResolutionDetailBindingList(SuperResolutionDetailBinding[] items, int count)
		{
			_items = items;
			Count = count;
		}
	}
}
