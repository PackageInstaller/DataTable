using System;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseArrayShareUIController : UIControllerBase
{
	public Action ActionOnClose;

	public Action<string> ActionOnImportBtnClick;

	private string m_pureShareCode;

	private string m_pureShareCodeFormat;

	private const string CodePattern = "\\d+$";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	[AutoBind("./Detail/InputField/CodeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_codeText;

	[AutoBind("./Detail/ButtonGroup/CopyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCopy;

	[AutoBind("./Detail/ButtonGroup/PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnPaste;

	[AutoBind("./Detail/ButtonGroup/ImportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnImport;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClose.AddClickListener(() =>
		{
			if (ActionOnClose != null)
			{
				ActionOnClose();
			}
		});
		m_btnCopy.AddClickListener(OnCopyBtnClick);
		m_btnPaste.AddClickListener(OnPasteBtnClick);
		m_btnImport.AddClickListener(OnImportBtnClick);
	}

	public void ShowUI(bool p1, string p2, string p3)
	{
		m_pureShareCode = p2;
		UserSummary userSummary = GameStaticVar.gamePlayer._0024izD();
		if (userSummary != null)
		{
			p2 = string.Format(StringTableId.StringTableId_SBSectShareCode.GetString().Replace("\\n", "\n"), userSummary.Name, p3, p2);
			string format = StringTableId.StringTableId_SBSectShareCode2.GetString().Replace("\\n", "\n");
			m_pureShareCodeFormat = string.Format(format, userSummary.Name, p3, m_pureShareCode);
		}
		m_inputField.text = (p1 ? p2 : string.Empty);
		m_inputField.interactable = !p1;
		m_codeText.supportRichText = p1;
		m_switchState.SetToUIStateExtra(p1 ? "Export" : "Import");
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_inputField.text = string.Empty;
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCopyBtnClick()
	{
		GUIUtility.systemCopyBuffer = m_pureShareCodeFormat;
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectCopied);
	}

	private void OnPasteBtnClick()
	{
		m_inputField.text = GUIUtility.systemCopyBuffer;
	}

	private void OnImportBtnClick()
	{
		if (string.IsNullOrEmpty(m_codeText.text) || m_codeText.text.Trim().Length > 1024)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectShareCodeIsNull);
			return;
		}
		Match match = Regex.Match(m_codeText.text.Trim(), "\\d+$");
		if (!match.Success)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectShareCodeIsNull);
		}
		else if (ActionOnImportBtnClick != null)
		{
			ActionOnImportBtnClick(match.Value);
		}
	}
}
