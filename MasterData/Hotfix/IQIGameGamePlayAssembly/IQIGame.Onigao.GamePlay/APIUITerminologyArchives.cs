using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class APIUITerminologyArchives
{
	public static string GetGroupName(int group)
	{
		if (group == 0)
		{
			return UIAPI.GetText(1000018);
		}
		return ((Terminology)group) switch
		{
			Terminology.ItnoDistrict => UIAPI.GetText(1000219), 
			Terminology.HaiboluDistrict => UIAPI.GetText(1000220), 
			Terminology.GiantWoodForest => UIAPI.GetText(1000221), 
			Terminology.FluorescentDesert => UIAPI.GetText(1000222), 
			Terminology.Copywriting => UIAPI.GetText(1000223), 
			Terminology.CombatTerminology => UIAPI.GetText(1000224), 
			_ => string.Empty, 
		};
	}

	public static string GetEmptySearch(string key)
	{
		return string.Format(UIAPI.GetText(1000225), key);
	}
}
