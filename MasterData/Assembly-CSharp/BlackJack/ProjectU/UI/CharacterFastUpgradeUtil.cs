using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CharacterFastUpgradeUtil
{
	public static bool CanShowFastUpgradeBtn(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (IsFastUpgradeMax(_1))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		return true;
	}

	public static bool CanOpenFastUpgrade(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (IsFastUpgradeMax(_1))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		if (!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor))
		{
			Debug.LogErrorFormat("CanOpenFastUpgrade error, can not find actor with charId {0}", _1);
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_CharFastUpgradeTipFull.GetString(), (configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty));
			}
			return false;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024Yhd();
		if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024Bjb())
		{
			CommonUtility.ShowErrorCodeStringInfo(11100);
			return false;
		}
		return true;
	}

	public static bool IsFastUpgradeMax(int _1)
	{
		if (_1 == 199999999)
		{
			return true;
		}
		if (!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor))
		{
			Debug.LogErrorFormat("IsFastUpgradeMax error, can not find actor with charId {0}", _1);
			return true;
		}
		GameStaticVar.gamePlayer._0024LHD(_1, out var _, out var _3);
		GameStaticVar.gamePlayer._0024MHD(_1, _3, out var _4);
		if (_4 == null || !_4._0024fgb())
		{
			return true;
		}
		return false;
	}
}
