using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleCommonTip : UIModule
{
	protected class Const
	{
		public static string txt_title = "txt_title";

		public static string go_btnConfirm = "go_btnConfirm";

		public static string txt_btnConfirm = "txt_btnConfirm";

		public static string go_btnCancel = "go_btnCancel";

		public static string txt_btnCancel = "txt_btnCancel";

		public static string onClick_close = "onClick_close";

		public static string onClick_cancel = "onClick_cancel";

		public static string onClick_confirm = "onClick_confirm";

		public static string onClick_bg = "onClick_bg";

		public static string go_btnExtra = "go_btnExtra";

		public static string txt_btnExtra = "txt_btnExtra";

		public static string onClick_extra = "onClick_extra";
	}

	private static string DEFAULT_TXT_TITLE => TDWordsTable.GetValue("notice_title_hint");

	private static string DEFAULT_TXT_CONFIRM => TDWordsTable.GetValue("common_window_1");

	private static string DEFAULT_TXT_CANCEL => TDWordsTable.GetValue("common_window_2");

	public override void Created()
	{
		InitDefaultInfo();
	}

	private void InitDefaultInfo()
	{
		bind.SetString(Const.txt_title, DEFAULT_TXT_TITLE);
		bind.SetString(Const.txt_btnConfirm, DEFAULT_TXT_CONFIRM);
		bind.SetString(Const.txt_btnCancel, DEFAULT_TXT_CANCEL);
		bind.SetBool(Const.go_btnConfirm, val: true);
		bind.SetBool(Const.go_btnCancel, val: true);
		bind.SetBool(Const.go_btnExtra, val: false);
	}

	public override void OnOpen()
	{
		bind.SetAction(Const.onClick_close, OnClick_Close);
		bind.SetAction(Const.onClick_cancel, OnClick_Cancel);
		bind.SetAction(Const.onClick_confirm, OnClick_Confirm);
		bind.SetAction(Const.onClick_bg, OnClick_Bg);
		bind.SetAction(Const.onClick_extra, OnClick_Extra);
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
	}

	public void InitModule(CommonTipParams param = null)
	{
		if (param == null)
		{
			InitDefaultInfo();
			return;
		}
		bind.SetString(Const.txt_title, string.IsNullOrEmpty(param.txtTitle) ? DEFAULT_TXT_TITLE : param.txtTitle);
		bind.SetString(Const.txt_btnConfirm, string.IsNullOrEmpty(param.txtConfirm) ? DEFAULT_TXT_CONFIRM : param.txtConfirm);
		bind.SetString(Const.txt_btnCancel, string.IsNullOrEmpty(param.txtCancel) ? DEFAULT_TXT_CANCEL : param.txtCancel);
		bind.SetBool(Const.go_btnConfirm, !param.hideConfirm);
		bind.SetBool(Const.go_btnCancel, !param.hideCancel);
		bind.SetBool(Const.go_btnExtra, !param.hideExtra);
		if (!string.IsNullOrEmpty(param.txtExtra))
		{
			bind.SetString(Const.txt_btnExtra, param.txtExtra);
		}
	}

	private void OnClick_Confirm()
	{
		Emit(EModuleCommonTipEvent.ClickConfirm);
	}

	private void OnClick_Cancel()
	{
		Emit(EModuleCommonTipEvent.ClickCancel);
	}

	private void OnClick_Close()
	{
		Emit(EModuleCommonTipEvent.ClickClose);
	}

	private void OnClick_Bg()
	{
		Emit(EModuleCommonTipEvent.ClickBg);
	}

	private void OnClick_Extra()
	{
		Emit(EModuleCommonTipEvent.ClickExtra);
	}
}
