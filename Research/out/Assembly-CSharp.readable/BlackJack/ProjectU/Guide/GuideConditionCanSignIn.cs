using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_CanSignIn)]
public class GuideConditionCanSignIn : GuideCondition
{
	protected override bool OnCheck()
	{
		if (GameStaticVar.gamePlayer._0024utD())
		{
			return true;
		}
		if (GetSignInGuideLocalState(out var p) && p != 5)
		{
			return true;
		}
		return false;
	}

	public static bool GetSignInGuideLocalState(out int p1)
	{
		return GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_Sign, -101, out p1);
	}

	public static void SetSignInGuideLocalState(int p1)
	{
		GetSignInGuideLocalState(out var p2);
		if (p2 != p1)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_Sign, -101);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_Sign, -101, p1);
		}
	}
}
