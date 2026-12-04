using System;
using System.IO;

namespace IQIGame.Onigao.GameAOT;

public class PlatformUtility
{
	public static long GetFreeDiskSpace()
	{
		try
		{
			return AndroidInterface.AndroidUtil.CallStatic<long>("GetAvailableSize", Array.Empty<object>());
		}
		catch (Exception)
		{
			return long.MaxValue;
		}
	}

	public static long GetCurrentDriveFreeSpaceInBytes()
	{
		DriveInfo driveInfo = new DriveInfo(Path.GetPathRoot(Directory.GetCurrentDirectory()));
		if (driveInfo.IsReady)
		{
			return driveInfo.AvailableFreeSpace;
		}
		return -1L;
	}
}
