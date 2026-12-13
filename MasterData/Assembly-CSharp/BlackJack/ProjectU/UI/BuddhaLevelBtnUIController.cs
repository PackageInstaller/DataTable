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

	public void SetBtnInfo(Action<ConfigDataBuddhaAffixLevelInfo> _1, ConfigDataBuddhaAffixLevelInfo _1, Text _1)
	{
		Init();
		m_levelInfo = _1;
		if (null != m_levelTxt)
		{
			m_levelTxt.text = ((_1 != null) ? string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelTip), _1.Level) : "0");
		}
		m_levelBgTxt = _1;
		if (null != m_levelBgTxt && null != m_levelTxt)
		{
			m_levelBgTxt.text = m_levelTxt.text;
		}
		EventOnLevelBtnClick = _1;
	}

	public void SetSelect(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", false, false);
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
