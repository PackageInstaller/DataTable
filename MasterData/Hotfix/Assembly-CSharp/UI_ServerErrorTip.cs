using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_ServerErrorTip : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_title;

	public UILabel uiLabel_errorCode;

	public UILabel uiLabel_errorInfo;

	public UILabel uiLabel_uinfo;

	public override void Init()
	{
		base.Init();
		if (uiLabel_uinfo != null)
		{
			uiLabel_uinfo.text = "";
		}
	}

	public override void ParseOptions(string[] options)
	{
		base.ParseOptions(options);
		if (options != null)
		{
			if (options.Length != 0)
			{
				uiLabel_title.text = options[0];
			}
			if (options.Length > 1)
			{
				uiLabel_errorCode.text = options[1];
			}
			if (options.Length > 2)
			{
				uiLabel_errorInfo.text = options[2];
			}
		}
	}

	public void CopyErrorCode()
	{
		GUIUtility.systemCopyBuffer = uiLabel_errorCode.text;
		CommonUI.ShowFloatText(Localization.Get("UI_Copy_Success"));
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
