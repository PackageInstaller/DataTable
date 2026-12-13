using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointMainItemUICtrl : UIControllerBase
{
	public AppointUnitInfo m_appointInfo;

	private List<CommonItemIconUIController> m_iconCtrls = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./BJGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sourceText;

	[AutoBind("./IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon;

	[AutoBind("./Icon/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./Icon/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./Icon/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TextGroup/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Grey", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_grey;

	[AutoBind("./Grey/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_locktext;

	[AutoBind("./Icon/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	public bool IsFunOpen => UIUtility.CheckFunctionOpen(m_appointInfo.m_config.FunctionType, _1: false);

	public event Action<AppointMainItemUICtrl> EventOnGoToAction;

	public void ShowItem(AppointUnitInfo _1)
	{
		m_appointInfo = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnGoToCb);
	}

	private void ShowInternal()
	{
		ShowContent();
		ShowReward();
	}

	private void ShowContent()
	{
		_ = IsFunOpen;
		ConfigDataAppointInfo config = m_appointInfo.m_config;
		m_ctrl.SetToUIStateExtra(m_appointInfo.m_isComplete ? "Normal" : "Grey");
		m_locktext.text = config.UnlockStr;
		m_nameText.text = config.Name;
		m_levelTxt.text = config.Level.ToString();
		m_sourceText.text = config.SourceStr;
		m_energyText.text = m_appointInfo.m_energyCost.ToString();
		m_image.SetActiveSafely(!string.IsNullOrEmpty(config.Icon));
		m_image.sprite = AssetUtility.GetSprite(config.Icon);
	}

	private void OnGoToCb()
	{
		if (EventOnGoToAction != null)
		{
			EventOnGoToAction(this);
		}
	}

	private void ShowReward()
	{
	}
}
