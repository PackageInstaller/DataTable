using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WinClose : Singleton<WinClose>
{
	private bool m_calling;

	public static event Action EventOnWinCloseBtnClick;

	public new void Init()
	{
	}

	private void OnCloseWindow()
	{
		if (!m_calling)
		{
			m_calling = true;
			string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_WinCloseConfirmTitle);
			string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_WinCloseConfirmContent);
			string.IsNullOrEmpty(value);
			if (string.IsNullOrEmpty(value2))
			{
				value2 = "Are you sure to exit?";
			}
			Application.Quit();
			m_calling = false;
		}
	}
}
