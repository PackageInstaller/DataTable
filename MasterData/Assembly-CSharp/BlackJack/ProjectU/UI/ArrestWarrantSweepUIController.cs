using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantSweepUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/BGImages/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_fullCountText;

	[AutoBind("./Detail/BGImages/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_lastCountText;

	[AutoBind("./Detail/TitleGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmBtn;

	[AutoBind("./Detail/TitleGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelBtn;

	[AutoBind("./Detail/BGImages/TextImage", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	public Action actionOnCloseBtnClicked;

	public Action actionOnConfirmBtnClicked;

	public Action actionOnCancelBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
	}

	public void UpdateView(ArrestWarrantInfo p1, int p2, int p3)
	{
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ArrestSweepNameFormat);
		m_titleText.text = string.Format(format, p1.config.TargetName, p1.level);
		m_lastCountText.text = p2.ToString();
		m_fullCountText.text = p3.ToString();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnConfirmBtnClicked()
	{
		if (actionOnConfirmBtnClicked != null)
		{
			actionOnConfirmBtnClicked();
		}
	}

	private void OnCancelBtnClicked()
	{
		if (actionOnCancelBtnClicked != null)
		{
			actionOnCancelBtnClicked();
		}
	}
}
