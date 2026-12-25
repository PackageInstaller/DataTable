using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFBtnUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_button;

	public Text m_titleTxt;

	public Text m_titleTxt2;

	public GameObject m_redMark;

	public Action<ConfigDataBackFlowActivity> m_onSelectActivity;

	public ConfigDataBackFlowActivity ActivityInfo { get; set; }

	private void Awake()
	{
		m_stateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_button = gameObject.GetComponent<ButtonEx>();
		m_titleTxt = transform.Find("Text1").GetComponent<Text>();
		m_titleTxt2 = transform.Find("Text2").GetComponent<Text>();
		m_button.onClick.AddListener(BtnClick);
		m_redMark = transform.Find("RedMark").gameObject;
	}

	public void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		ActivityInfo = p1;
		m_redMark.SetActiveSafely(OperateBackFlowUtil.HaveRedPoint(p1));
		m_titleTxt.text = ((p1 != null) ? ConfigDataUtils._0024Shb(p1.TitleStrKey) : "loc is null");
		m_titleTxt2.text = m_titleTxt.text;
	}

	public void UpdateSelect(ConfigDataBackFlowActivity p1)
	{
		bool flag = p1 == ActivityInfo;
		m_stateCtrl.SetToUIStateExtra(flag ? "Secelected" : "Un");
	}

	private void BtnClick()
	{
		if (m_onSelectActivity != null)
		{
			m_onSelectActivity(ActivityInfo);
		}
	}
}
