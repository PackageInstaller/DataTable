using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WinPlatform;
using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WinClose : Singleton<WinClose>
{
	private bool m_calling;

	public static event Action EventOnWinCloseBtnClick;

	public new void Init()
	{
		if (!Singleton<WinPlatWindow>.Instance.IsInitOk())
		{
			Debug.Log("[WinPlatWindow] init error");
		}
		else if (Singleton<WinPlatWindow>.Instance.HookWinProc())
		{
			m_calling = false;
			WinPlatWindow.EventOnCloseWindow += OnCloseWindow;
		}
	}

	private void OnCloseWindow()
	{
		if (!m_calling)
		{
			m_calling = true;
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_WinCloseConfirmTitle);
			string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_WinCloseConfirmContent);
			if (string.IsNullOrEmpty(text))
			{
				text = "TDJ";
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "Are you sure to exit?";
			}
			if (Singleton<WinPlatWindow>.Instance.ShowMsgBox(text2, text))
			{
				Application.Quit();
			}
			m_calling = false;
		}
	}
}
