using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectSample;

namespace BlackJack.ProjectU.UI;

internal static class TaiWuUIExitUtility
{
	public static bool WillReturnToTaiWuXiShuai(UIIntent _1)
	{
		UIIntent uIIntent = ((!(_1 is UIIntentReturnable uIIntentReturnable)) ? null : uIIntentReturnable.PrevTaskIntent);
		if (uIIntent != null)
		{
			return ProjectUUITaskRegister.IsUITaskInSubUIGroup(uIIntent.TargetTaskName, ProjectUUITaskRegister.SubUIGroup.TaiWuXiShuai);
		}
		return false;
	}

	public static void StopTaiWuXiShuaiSubUIGroup(string _1 = null)
	{
		ProjectUUITaskRegister.StopUITaskBySubUIGroup(ProjectUUITaskRegister.SubUIGroup.TaiWuXiShuai, _1);
	}

	public static void StopTaiWuUnrealSeaSubUIGroup(string _1 = null)
	{
		ProjectUUITaskRegister.StopUITaskBySubUIGroup(ProjectUUITaskRegister.SubUIGroup.TaiWuUnrealSea, _1);
	}

	public static void StopAllTaiWuSubUIGroups(string _1 = null)
	{
		StopTaiWuUnrealSeaSubUIGroup(_1);
		StopTaiWuXiShuaiSubUIGroup(_1);
	}

	public static void CleanTaiWuCricketSpinePool()
	{
		TaiWuXiShuaiUIUtility.CleanCricketSpinePool();
	}
}
