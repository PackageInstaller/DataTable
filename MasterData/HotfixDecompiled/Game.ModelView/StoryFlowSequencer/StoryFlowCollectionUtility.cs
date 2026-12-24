namespace StoryFlowSequencer
{
	public static class StoryFlowCollectionUtility
	{
		public static bool Contains<T>(IEnumerable<T> source, T value)
		{
			foreach (T item in source)
			{
				if (EqualityComparer<T>.Default.Equals(item, value))
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)(0) != 0;
		}
	}
}
