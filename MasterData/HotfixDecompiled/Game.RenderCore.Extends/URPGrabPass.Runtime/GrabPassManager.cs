namespace URPGrabPass.Runtime
{
	public class GrabPassManager
	{
		public static GrabPassManager Instance;

		private readonly List<GrabPassItem> _items = new List<GrabPassItem>();

		static GrabPassManager()
		{
			if (Instance == null)
			{
				Instance = new GrabPassManager();
			}
		}

		public void AddGrabPassItem(GrabPassItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_items.Contains(item))
					{
						break;
					}
					return;
				case 0:
					_items.Add(item);
					return;
				}
				num = 0;
			}
		}

		public void RemoveGrabPassItem(GrabPassItem item)
		{
			_items.Remove(item);
		}

		public int GetGrabPassItemCount()
		{
			return _items.Count;
		}
	}
}
