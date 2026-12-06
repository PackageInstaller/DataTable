using System;
using System.Linq;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_EditName : UIBase
{
	public int NAME_NUMBER_MIN = 2;

	public GameObject uiObj_tip;

	public UI2DSprite uiSprite_cost;

	public UILabel uiLabel_count;

	public UILabel uiLabel_name;

	public UIInput uiInput_name;

	public UI2DSprite ui2DSprite_btnBg;

	public UILabel uiLabel_btnText;

	private Ctrl_Tips _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_Rename>(CallBack_RefreshData);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestRenameData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_Rename>(CallBack_RefreshData);
	}

	public void CB_Confirm()
	{
		if (!GLMisc.TextCheck(uiInput_name.value, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_NAME_LENGTH_MAX), GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_NAME_LENGTH_MIN)))
		{
			return;
		}
		long num = Misc.GetServerTime_tsMs() - Singleton<PlayerManager>.Get().Master.NameUpdateAt;
		bool flag = true;
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(num);
			int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_RENAME_TIME_INTERVAL);
			if (timeSpan.TotalMinutes < (double)num2)
			{
				timeSpan = TimeSpan.FromMinutes((int)Mathf.Ceil((float)num2 - (float)timeSpan.TotalMinutes));
				flag = false;
				if (timeSpan.TotalHours >= 1.0)
				{
					CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Rename_RestTime"), timeSpan.Hours, timeSpan.Minutes));
				}
				else
				{
					CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Rename_RestTime2"), timeSpan.Minutes));
				}
			}
		}
		if (flag)
		{
			if (uiInput_name.value.Any(char.IsPunctuation))
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Rename_Punctuation"));
			}
			else if (MonoSingleton<VGMain>.Get().HasBlackWords(uiInput_name.value))
			{
				CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10101_SensitiveWord"));
			}
			else
			{
				_ctrl.RP_Rename(uiInput_name.value);
			}
		}
	}

	private void CallBack_RefreshData(VecInt2 cost, string name)
	{
		uiLabel_name.text = "";
		uiInput_name.value = uiLabel_name.text;
		uiInput_name.defaultText = Localization.Get("CS_AutoExportText40");
	}

	public void OnInputValueChange()
	{
		string value = uiInput_name.value;
		int stringLength = GLMisc.getStringLength(value);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_NAME_LENGTH_MAX) * 2;
		if (stringLength > num)
		{
			uiInput_name.value = value.Substring(0, GetSubIndex(value, num));
			CommonUI.ShowFloatText(Localization.Get("UIPop_EditName_OutLimit"));
		}
	}

	private int GetSubIndex(string in_str, int max)
	{
		int num = 0;
		byte[] bytes = new ASCIIEncoding().GetBytes(in_str);
		for (int i = 0; i <= bytes.Length - 1; i++)
		{
			if (bytes[i] == 63)
			{
				num++;
			}
			num++;
			if (num > max)
			{
				return i;
			}
		}
		return 0;
	}
}
