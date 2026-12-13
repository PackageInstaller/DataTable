using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_CanSignIn)]
public class GuideConditionCanSignIn : GuideCondition
{
	protected override bool OnCheck()
	{
		if (GameStaticVar.gamePlayer._0024cnD())
		{
			return true;
		}
		if (GetSignInGuideLocalState(out var ) &&  != 5)
		{
			return true;
		}
		return false;
	}

	public static bool GetSignInGuideLocalState(out int _1)
	{
		return GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_Sign, -101, out _1);
	}

	public static void SetSignInGuideLocalState(int _1)
	{
		GetSignInGuideLocalState(out var _2);
		if (_2 != _1)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_Sign, -101);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_Sign, -101, _1);
		}
	}
}
