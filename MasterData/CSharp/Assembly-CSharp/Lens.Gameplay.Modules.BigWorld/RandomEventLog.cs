namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEventLog
{
	public static bool openFlag = false;

	public static string folderPath = "c:/random_evt";

	public static string filePathFormat = "{0}/{1}.txt";

	public static FileLogger m_logger;

	public static string prefix = "[{0}]RandomEvt:{1}";

	public static void Print(string log)
	{
	}

	public static void Close()
	{
	}

	private static void InitLogger()
	{
	}
}
