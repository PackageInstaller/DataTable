namespace YIUIFramework
{
	public static class StreamingAssets
	{
		private static AndroidJavaObject assetManager;

		private static Dictionary<string, HashSet<string>> folderLookup;

		static StreamingAssets()
		{
			folderLookup = new Dictionary<string, HashSet<string>>();
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				UnityEngine.Debug.LogError("Can not find android Java class: com.unity3d.player.UnityPlayer");
				return;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				UnityEngine.Debug.LogError("Can not get method: currentActivity");
				return;
			}
			assetManager = androidJavaObject.Call<AndroidJavaObject>("getAssets", Array.Empty<object>());
			if (assetManager == null)
			{
				UnityEngine.Debug.LogError("Can not get assetManager.");
			}
		}

		public static string ReadAllText(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(2543))
			{
				return WrappersManagerImpl.GetPatch(2543).__Gen_Wrap_229(filePath);
			}
			AndroidJavaObject androidJavaObject = assetManager.Call<AndroidJavaObject>("open", new object[1] { filePath });
			int size = androidJavaObject.Call<int>("available", Array.Empty<object>());
			IntPtr intPtr = AndroidJNI.NewByteArray(size);
			IntPtr methodID = AndroidJNIHelper.GetMethodID(androidJavaObject.GetRawClass(), "read", "([B)I");
			size = AndroidJNI.CallIntMethod(androidJavaObject.GetRawObject(), methodID, new jvalue[1]
			{
				new jvalue
				{
					l = intPtr
				}
			});
			byte[] bytes = AndroidJNI.FromByteArray(intPtr);
			AndroidJNI.DeleteLocalRef(intPtr);
			androidJavaObject.Call("close");
			androidJavaObject.Dispose();
			return Encoding.ASCII.GetString(bytes, 0, size);
		}

		public static bool Existed(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(2544))
			{
				return WrappersManagerImpl.GetPatch(2544).__Gen_Wrap_21(filePath);
			}
			string directoryName = Path.GetDirectoryName(filePath);
			string fileName = Path.GetFileName(filePath);
			return GetFilesInDir(directoryName).Contains(fileName);
		}

		private static HashSet<string> GetFilesInDir(string dir)
		{
			if (WrappersManagerImpl.IsPatched(2545))
			{
				return WrappersManagerImpl.GetPatch(2545).__Gen_Wrap_503(dir);
			}
			if (!folderLookup.TryGetValue(dir, out var value))
			{
				value = new HashSet<string>();
				string[] array = assetManager.Call<string[]>("list", new object[1] { dir });
				foreach (string item in array)
				{
					value.Add(item);
				}
				folderLookup.Add(dir, value);
			}
			return value;
		}
	}
}
