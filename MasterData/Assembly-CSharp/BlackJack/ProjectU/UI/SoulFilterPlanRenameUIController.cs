using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanRenameUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn1;

	[AutoBind("./MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./MainRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./MainRoot/InputField/SureBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./MainRoot/InputField/CancelBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./MainRoot/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	public event Action<string> EventOnConfirm;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		m_closeBtn1.OnClick.AddListener(OnCloseBtnClick);
		m_cancelBtn.OnClick.AddListener(OnCloseBtnClick);
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
	}

	public void ShowOrCloseEffect(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Open" : "Close");
	}

	private void OnCloseBtnClick()
	{
		ShowOrCloseEffect(p1: false);
	}

	private void OnConfirmBtnClick()
	{
		OnCloseBtnClick();
		if (EventOnConfirm != null)
		{
			EventOnConfirm(m_inputField.text);
		}
	}

	public void UpdatePanelInfo(string p1)
	{
		m_inputField.text = p1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulFilterPlanTip5);
			m_countTxt.text = string.Format(format, projectUPlayerContext.GamePlayer._0024vdD().Count(), ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount));
		}
	}
}
