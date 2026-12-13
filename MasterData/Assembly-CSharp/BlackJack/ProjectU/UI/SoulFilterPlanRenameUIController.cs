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

	public void ShowOrCloseEffect(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Open" : "Close");
	}

	private void OnCloseBtnClick()
	{
		ShowOrCloseEffect(_1: false);
	}

	private void OnConfirmBtnClick()
	{
		OnCloseBtnClick();
		if (EventOnConfirm != null)
		{
			EventOnConfirm(m_inputField.text);
		}
	}

	public void UpdatePanelInfo(string _1)
	{
		m_inputField.text = _1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulFilterPlanTip5);
			m_countTxt.text = string.Format(format, projectUPlayerContext.GamePlayer._0024tcD().Count(), ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount));
		}
	}
}
