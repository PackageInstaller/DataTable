namespace Exceptionless.Models.Collections
{
	public class ChangedEventArgs<T> : EventArgs
	{
		public T Item { get; private set; }

		public ChangedAction Action { get; private set; }

		public ChangedEventArgs(T item, ChangedAction action)
		{
			Item = item;
			Action = action;
		}
	}
}
