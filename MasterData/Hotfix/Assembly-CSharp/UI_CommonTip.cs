using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CommonTip : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_textInfo;

	public UILabel uiLabel_title;

	public GameObject uiObj_btnSure;

	public GameObject uiObj_btnCancel;

	public GameObject uiObj_btnComfirm;

	public UILabel uiLabel_cancel;

	public UILabel uiLabel_sure;

	public UILabel uiLabel_comfirm;

	public GameObject uiObj_todayNotTips;

	public UI2DSprite sprite_todayNotTips;

	public UILabel uiLabel_uinfo;

	private Action _sureAction;

	private Action _canelAction;

	private Action<bool> _todayNotTipsAction;

	private bool _canClickSpace = true;

	private bool _todayNotTips;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_CommonTip>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_ConfirmTip>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_CommonTip2>(CallBack_InitAction);
		_canClickSpace = true;
		if (uiLabel_uinfo != null)
		{
			uiLabel_uinfo.text = "";
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CommonTip>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ConfirmTip>(CallBack_InitAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CommonTip2>(CallBack_InitAction);
	}

	private void CallBack_InitAction(string _text, string _title, Action _sure, Action _cancel, bool clickSpace, string sureStr, string cancelStr)
	{
		_sureAction = _sure;
		_canelAction = _cancel;
		GLMisc.SetActive(uiObj_btnSure, in_enable: true);
		GLMisc.SetActive(uiObj_btnCancel, in_enable: true);
		GLMisc.SetActive(uiObj_btnComfirm, in_enable: false);
		GLMisc.SetActive(uiObj_todayNotTips, in_enable: false);
		uiLabel_title.text = (string.IsNullOrEmpty(_title) ? GLMisc.StringText("Code_UI_PopConfirm__title") : _title);
		uiLabel_textInfo.text = _text;
		_canClickSpace = clickSpace;
		if (!string.IsNullOrEmpty(sureStr))
		{
			GLMisc.SetText(uiLabel_sure, sureStr);
		}
		else
		{
			GLMisc.SetText(uiLabel_sure, GLMisc.StringText("UI_CommonUseItemPop1or2_v2__confirm"));
		}
		if (!string.IsNullOrEmpty(cancelStr))
		{
			GLMisc.SetText(uiLabel_cancel, cancelStr);
		}
		else
		{
			GLMisc.SetText(uiLabel_cancel, GLMisc.StringText("UI_CommonUseItemPop1or2_v2__cancel"));
		}
	}

	private void CallBack_InitAction(string text, string title, Action sure, bool clickSpace, string confirmStr)
	{
		_sureAction = sure;
		_canelAction = sure;
		_canClickSpace = clickSpace;
		GLMisc.SetActive(uiObj_btnSure, in_enable: false);
		GLMisc.SetActive(uiObj_btnCancel, in_enable: false);
		GLMisc.SetActive(uiObj_btnComfirm, in_enable: true);
		GLMisc.SetActive(uiObj_todayNotTips, in_enable: false);
		uiLabel_textInfo.text = text;
		uiLabel_title.text = (string.IsNullOrEmpty(title) ? GLMisc.StringText("Code_UI_PopConfirm__title") : title);
		if (!string.IsNullOrEmpty(confirmStr))
		{
			GLMisc.SetText(uiLabel_comfirm, confirmStr);
		}
		else
		{
			GLMisc.SetText(uiLabel_comfirm, GLMisc.StringText("UI_CommonUseItemPop1or2_v2__confirm"));
		}
	}

	private void CallBack_InitAction(CommonTips_Data commonTips_Data)
	{
		if (commonTips_Data != null)
		{
			_sureAction = commonTips_Data._sure;
			_canelAction = commonTips_Data._cancel;
			GLMisc.SetActive(uiObj_btnSure, in_enable: true);
			GLMisc.SetActive(uiObj_btnCancel, in_enable: true);
			GLMisc.SetActive(uiObj_btnComfirm, in_enable: false);
			uiLabel_title.text = (string.IsNullOrEmpty(commonTips_Data._title) ? GLMisc.StringText("Code_UI_PopConfirm__title") : commonTips_Data._title);
			uiLabel_textInfo.text = commonTips_Data._text;
			_canClickSpace = commonTips_Data.clickSpace;
			if (!string.IsNullOrEmpty(commonTips_Data.sureStr))
			{
				GLMisc.SetText(uiLabel_sure, commonTips_Data.sureStr);
			}
			else
			{
				GLMisc.SetText(uiLabel_sure, GLMisc.StringText("UI_CommonUseItemPop1or2_v2__confirm"));
			}
			if (!string.IsNullOrEmpty(commonTips_Data.cancelStr))
			{
				GLMisc.SetText(uiLabel_cancel, commonTips_Data.cancelStr);
			}
			else
			{
				GLMisc.SetText(uiLabel_cancel, GLMisc.StringText("UI_CommonUseItemPop1or2_v2__cancel"));
			}
			GLMisc.SetActive(uiObj_todayNotTips, commonTips_Data.isShowTodayNotips);
			_todayNotTips = commonTips_Data.isTodayNotTips;
			_todayNotTipsAction = commonTips_Data._todayNotTipsAction;
			RefreshTodayNotTips();
		}
	}

	private void RefreshTodayNotTips()
	{
		if (_todayNotTips)
		{
			GLMisc.SetColor(sprite_todayNotTips, "FF8560");
		}
		else
		{
			GLMisc.SetColor(sprite_todayNotTips, "000000");
		}
	}

	public void CB_Quit()
	{
		if (_canClickSpace)
		{
			CB_BottomBack();
		}
	}

	public void CB_Enter()
	{
		base.CB_BottomBack();
		_sureAction?.Invoke();
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_canelAction?.Invoke();
	}

	public void CB_TodayNotTips()
	{
		_todayNotTips = !_todayNotTips;
		RefreshTodayNotTips();
		_todayNotTipsAction?.Invoke(_todayNotTips);
	}
}
