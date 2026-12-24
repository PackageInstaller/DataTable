namespace VGame.ModelView.Profile.PlatformPerformance
{
	public readonly struct SuperResolutionAlgorithmList
	{
		private readonly ISuperResolutionAlgorithm[] _items;

		public readonly int Count;

		public ISuperResolutionAlgorithm this[int index] => _items[index];

		public ISuperResolutionAlgorithm Default
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Count != 0)
						{
							break;
						}
						return null;
					case 0:
						return _items[0];
					}
					num = 0;
				}
			}
		}

		public bool IsEmpty => Count == 0;

		internal SuperResolutionAlgorithmList(ISuperResolutionAlgorithm[] items, int count)
		{
			_items = items;
			Count = count;
		}
	}
}
