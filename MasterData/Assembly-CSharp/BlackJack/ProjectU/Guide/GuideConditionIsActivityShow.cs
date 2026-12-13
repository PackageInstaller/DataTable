using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsActivityShow)]
public class GuideConditionIsActivityShow : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		bool param2 = GetParam<bool>(1);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(param);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		return (currServerTime > iLBOperationalActivityBase._0024rIe() && currServerTime < iLBOperationalActivityBase._0024SIe()) == param2;
	}
}
