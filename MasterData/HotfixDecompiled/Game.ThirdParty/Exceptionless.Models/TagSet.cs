namespace Exceptionless.Models
{
	public class TagSet : HashSet<string>
	{
		private class DisposableTag : IDisposable
		{
			private readonly TagSet _items;

			public string Value { get; private set; }

			public DisposableTag(TagSet items, string value)
			{
				_items = items;
				Value = value;
			}

			public void Dispose()
			{
				if (_items.Contains(Value))
				{
					_items.Remove(Value);
				}
			}
		}

		public TagSet()
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
		}

		public TagSet(IEnumerable<string> values)
			: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
		{
			foreach (string value in values)
			{
				Add(value);
			}
		}

		public new IDisposable Add(string item)
		{
			base.Add(item);
			return new DisposableTag(this, item);
		}
	}
}
