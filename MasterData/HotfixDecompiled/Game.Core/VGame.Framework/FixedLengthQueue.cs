namespace VGame.Framework
{
	public class FixedLengthQueue<T> : Queue<T>
	{
		private readonly int _length = 1;

		public bool IsEmpty => Count == 0;

		public FixedLengthQueue(int length)
			: base(length)
		{
			_length = length;
		}

		public new virtual void Enqueue(T item)
		{
			if (Count >= _length)
			{
				T item2 = Dequeue();
				OnDrop(item2);
			}
			base.Enqueue(item);
		}

		protected virtual void OnDrop(T item)
		{
		}
	}
}
