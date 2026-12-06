using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public static class PopUpUI
{
	private static readonly string _GOTO_NAME__ANNOUNCE = Localization.Get("CS_AutoExportText20");

	private static readonly string _GOTO_NAME__CHECK_IN = "目标/签到";

	private static List<string> _waitPopUpGoto = new List<string>();

	private static bool _isCheckInChecked = false;

	private static int _announceBusinessId = -1;

	public static void UpdateMe()
	{
		if (!(Time.timeSinceLevelLoad < 1f))
		{
			if (!_isCheckInChecked && IsMonthCheckInOpen())
			{
				_isCheckInChecked = true;
				updataSigin();
			}
			updatePopShow();
		}
	}

	public static void Reset()
	{
		_isCheckInChecked = false;
		_announceBusinessId = -1;
	}

	public static bool IsMonthCheckInOpen()
	{
		return true;
	}

	private static void popCheckIn()
	{
		if (!_waitPopUpGoto.Contains(_GOTO_NAME__CHECK_IN))
		{
			_waitPopUpGoto.Insert(0, _GOTO_NAME__CHECK_IN);
		}
	}

	private static void popAnnounce()
	{
		if (!_waitPopUpGoto.Contains(_GOTO_NAME__ANNOUNCE))
		{
			_waitPopUpGoto.Add(_GOTO_NAME__ANNOUNCE);
		}
	}

	private static void updataSigin()
	{
	}

	private static void updatePopShow()
	{
		if (!MonoSingleton<UIMgr>.Get().IsOpenedUIsHasEnableBGBlur() && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Loading) && _waitPopUpGoto.Count != 0)
		{
			string keyStr = _waitPopUpGoto.get_Item(0);
			_waitPopUpGoto.RemoveAt(0);
			HelperGotoUI.Go(keyStr);
			if (_announceBusinessId > 0)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Announce__centerOnBusoness>(new object[1] { _announceBusinessId });
			}
		}
	}
}
