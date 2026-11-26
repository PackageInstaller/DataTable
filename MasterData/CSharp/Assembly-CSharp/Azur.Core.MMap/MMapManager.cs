using Lens.Framework.Managers;

namespace Azur.Core.MMap;

public static class MMapManager
{
	private static bool m_HasInitialized;

	public static void Initialize()
	{
		InitMMapModules();
	}

	public static void InitializeAfterOtherManager()
	{
	}

	public static void InitializeOnLoading()
	{
		if (!m_HasInitialized)
		{
			m_HasInitialized = true;
			if (DeviceGradeHelper.IsLowMemoryDevice())
			{
				MemoryMapHelper.Scan();
			}
			else
			{
				MemoryMapHelper.SetReadFromMemory(readFromMemory: true);
			}
		}
	}

	private static void InitMMapModules()
	{
		SODataManager.CreateInstance();
	}

	public static void Dispose()
	{
		SODataManager.DestroyInstance();
	}
}
