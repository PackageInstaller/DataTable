namespace NativeGalleryNamespace
{
	public class NGMediaReceiveCallbackAndroid : AndroidJavaProxy
	{
		private readonly NativeGallery.MediaPickCallback callback;

		private readonly NativeGallery.MediaPickMultipleCallback callbackMultiple;

		private readonly NGCallbackHelper callbackHelper;

		public NGMediaReceiveCallbackAndroid(NativeGallery.MediaPickCallback callback, NativeGallery.MediaPickMultipleCallback callbackMultiple)
			: base("com.yasirkula.unity.NativeGalleryMediaReceiver")
		{
			this.callback = callback;
			this.callbackMultiple = callbackMultiple;
			callbackHelper = NGCallbackHelper.Create(autoDestroyWithCallback: true);
		}

		[Preserve]
		public void OnMediaReceived(string path)
		{
			callbackHelper.CallOnMainThread(() =>
			{
				callback((!string.IsNullOrEmpty(path)) ? path : null);
			});
		}

		[Preserve]
		public void OnMultipleMediaReceived(string paths)
		{
			string[] result = null;
			if (!string.IsNullOrEmpty(paths))
			{
				string[] array = paths.Split('>');
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						num++;
					}
				}
				if (num == 0)
				{
					array = new string[0];
				}
				else if (num != array.Length)
				{
					string[] array2 = new string[num];
					int j = 0;
					int num2 = 0;
					for (; j < array.Length; j++)
					{
						if (!string.IsNullOrEmpty(array[j]))
						{
							array2[num2++] = array[j];
						}
					}
					array = array2;
				}
				result = array;
			}
			callbackHelper.CallOnMainThread(() =>
			{
				callbackMultiple((result != null && result.Length != 0) ? result : null);
			});
		}
	}
}
