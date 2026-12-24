namespace VGame.RenderCore
{
	public sealed class RenderAssetRequest<T> where T : UnityEngine.Object
	{
		private RenderAssetLoader.Entry _entry;

		public bool IsValid => _entry != null;

		public bool IsDone
		{
			get
			{
				if (_entry != null)
				{
					return _entry.IsDone;
				}
				return (byte)(1) != 0;
			}
		}

		public T Asset
		{
			get
			{
				if (_entry == null || !_entry.IsDone)
				{
					return null;
				}
				return _entry.Asset as T;
			}
		}

		internal RenderAssetRequest(RenderAssetLoader.Entry entry)
		{
			_entry = entry;
		}

		public void OnCompleted(Action<T> callback)
		{
			if (callback == null)
			{
				return;
			}
			if (IsDone)
			{
				callback(Asset);
				return;
			}
			RenderAssetLoader.Entry entry = _entry;
			entry.Completed = (Action<UnityEngine.Object>)Delegate.Combine(entry.Completed, (Action<UnityEngine.Object>)((UnityEngine.Object asset) =>
			{
				if (_entry != null)
				{
					callback(asset as T);
				}
			}));
		}

		public void Release()
		{
			RenderAssetLoader.Entry entry = _entry;
			_entry = null;
			RenderAssetLoader.Release((RenderAssetLoader.Entry)(entry));
		}
	}
}
