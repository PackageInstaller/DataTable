using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaLevelBtnUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_btn;

	public Text m_levelTxt;

	public Text m_levelBgTxt;

	public ConfigDataBuddhaAffixLevelInfo m_levelInfo { get; private set; }

	public event Action<ConfigDataBuddhaAffixLevelInfo> EventOnLevelBtnClick;

	private void Awake()
	{
		Init();
	}

	public void SetBtnInfo(Action<ConfigDataBuddhaAffixLevelInfo> p1, ConfigDataBuddhaAffixLevelInfo p2, Text p3)
	{
		Init();
		m_levelInfo = p2;
		if (null != m_levelTxt)
		{
			m_levelTxt.text = ((p2 != null) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), p2.Level) : "0");
		}
		m_levelBgTxt = p3;
		if (null != m_levelBgTxt && null != m_levelTxt)
		{
			m_levelBgTxt.text = m_levelTxt.text;
		}
		EventOnLevelBtnClick = p1;
	}

	public void SetSelect(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2: false, p3: false);
	}

	private void OnClick()
	{
		if (EventOnLevelBtnClick != null)
		{
			EventOnLevelBtnClick(m_levelInfo);
		}
	}

	private void Init()
	{
		if (!(m_stateCtrl != null))
		{
			m_stateCtrl = GetComponent<CommonUIStateController>();
			m_btn = GetComponent<ButtonEx>();
			m_levelTxt = transform.Find("ValueText").GetComponent<Text>();
			m_btn.OnClick.AddListener(OnClick);
		}
	}
}
