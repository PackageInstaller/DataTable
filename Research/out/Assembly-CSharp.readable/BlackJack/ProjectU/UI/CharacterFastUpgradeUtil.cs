using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CharacterFastUpgradeUtil
{
	public static bool CanShowFastUpgradeBtn(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterFastUpgrage, p2))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (IsFastUpgradeMax(p1))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		return true;
	}

	public static bool CanOpenFastUpgrade(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterFastUpgrage, p2))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (IsFastUpgradeMax(p1))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			Debug.LogErrorFormat("CanOpenFastUpgrade error, can not find actor with charId {0}", p1);
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024dnd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb())
		{
			CommonUtility.ShowErrorCodeStringInfo(11100);
			return false;
		}
		return true;
	}

	public static bool IsFastUpgradeMax(int p1)
	{
		if (p1 == 199999999)
		{
			return true;
		}
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor))
		{
			Debug.LogErrorFormat("IsFastUpgradeMax error, can not find actor with charId {0}", p1);
			return true;
		}
		GameStaticVar.gamePlayer._0024DoD(p1, out var _, out var p3);
		GameStaticVar.gamePlayer._0024EoD(p1, p3, out var p4);
		if (p4 == null || !p4._0024NGb())
		{
			return true;
		}
		return false;
	}
}
