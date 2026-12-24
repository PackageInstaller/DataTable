namespace Patch
{
	public static class DeviceStorage
	{
		public static long GetAvailableFreeSpace(string path)
		{
			if (WrappersManagerImpl.IsPatched(110))
			{
				return WrappersManagerImpl.GetPatch(110).__Gen_Wrap_26(path);
			}
			long freeSpaceByAndroidStatFs = GetFreeSpaceByAndroidStatFs(path);
			if (freeSpaceByAndroidStatFs >= 0)
			{
				return freeSpaceByAndroidStatFs;
			}
			return GetFreeSpaceByGpm();
		}

		public static long GetAvailableFreeSpaceInMB(string path)
		{
			if (WrappersManagerImpl.IsPatched(115))
			{
				return WrappersManagerImpl.GetPatch(115).__Gen_Wrap_26(path);
			}
			long availableFreeSpace = GetAvailableFreeSpace(path);
			if (availableFreeSpace < 0)
			{
				return -1L;
			}
			return availableFreeSpace / 1048576;
		}

		private static string ResolveExistingDir(string path)
		{
			if (WrappersManagerImpl.IsPatched(112))
			{
				return WrappersManagerImpl.GetPatch(112).__Gen_Wrap_8(path);
			}
			try
			{
				if (!string.IsNullOrEmpty(path))
				{
					string text = path.Replace('\\', '/');
					for (int i = 0; i < 64; i++)
					{
						if (string.IsNullOrEmpty(text))
						{
							break;
						}
						if (Directory.Exists(text))
						{
							return text;
						}
						DirectoryInfo parent = Directory.GetParent(text);
						if (parent != null)
						{
							text = parent.FullName;
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[DeviceStorage] ResolveExistingDir 异常 path=" + path + ", ex=" + ex.Message);
			}
			return PatchPathLayout.PersistentDataPath;
		}

		private static long GetFreeSpaceByDriveInfo(string path)
		{
			if (WrappersManagerImpl.IsPatched(116))
			{
				return WrappersManagerImpl.GetPatch(116).__Gen_Wrap_26(path);
			}
			try
			{
				string text = ResolveExistingDir(path);
				if (string.IsNullOrEmpty(text))
				{
					return -1L;
				}
				string pathRoot = Path.GetPathRoot(Path.GetFullPath(text));
				if (string.IsNullOrEmpty(pathRoot))
				{
					return -1L;
				}
				DriveInfo driveInfo = new DriveInfo(pathRoot);
				if (!driveInfo.IsReady)
				{
					PatchLog.Warning("[DeviceStorage] DriveInfo 未就绪, root=" + pathRoot);
					return -1L;
				}
				return driveInfo.AvailableFreeSpace;
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[DeviceStorage] DriveInfo 查询失败 path=" + path + ", ex=" + ex.Message);
				return -1L;
			}
		}

		private static long GetFreeSpaceByAndroidStatFs(string path)
		{
			if (WrappersManagerImpl.IsPatched(111))
			{
				return WrappersManagerImpl.GetPatch(111).__Gen_Wrap_26(path);
			}
			string text = ResolveExistingDir(path);
			if (string.IsNullOrEmpty(text))
			{
				return -1L;
			}
			try
			{
				using AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.os.StatFs", text);
				long num = androidJavaObject.Call<long>("getAvailableBytes", Array.Empty<object>());
				if (num >= 0)
				{
					return num;
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[DeviceStorage] StatFs.getAvailableBytes 失败, 回退分块接口: " + ex.Message);
			}
			try
			{
				using AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.os.StatFs", text);
				long num2 = androidJavaObject2.Call<long>("getBlockSizeLong", Array.Empty<object>());
				long num3 = androidJavaObject2.Call<long>("getAvailableBlocksLong", Array.Empty<object>());
				if (num2 > 0 && num3 >= 0)
				{
					return num2 * num3;
				}
			}
			catch (Exception ex2)
			{
				PatchLog.Warning("[DeviceStorage] StatFs 分块接口失败: " + ex2.Message);
			}
			return -1L;
		}

		private static long GetFreeSpaceByGpm()
		{
			if (WrappersManagerImpl.IsPatched(114))
			{
				return WrappersManagerImpl.GetPatch(114).__Gen_Wrap_27();
			}
			try
			{
				int diskStorageAvailableSizeInKiB = GPMAgent.GetDiskStorageAvailableSizeInKiB();
				if (diskStorageAvailableSizeInKiB > 0)
				{
					return (long)diskStorageAvailableSizeInKiB * 1024L;
				}
				PatchLog.Info($"[DeviceStorage] GPMAgent 返回非法值: {diskStorageAvailableSizeInKiB}");
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[DeviceStorage] GPMAgent 查询失败: " + ex.Message);
			}
			return -1L;
		}
	}
}
