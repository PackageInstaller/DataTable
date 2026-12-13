using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneySelectBoxItem : MonoBehaviour
{
	private Action<int> m_eventOnSelect;

	private int m_param;

	private int m_showType;

	public CommonUIStateController m_stateCtrl;

	public Text m_text;

	public ButtonEx m_button;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_text = transform.Find("Text").GetComponent<Text>();
		m_button = transform.GetComponent<ButtonEx>();
		m_button.OnClick.AddListener(OnBtnClick);
	}

	public void UpdateYear(int _1, int _1, Action<int> _1)
	{
		m_showType = 1;
		m_eventOnSelect = _1;
		m_param = _1;
		m_text.text = string.Format(StringTableId.StringTableId_XFormat_X_Year.GetString(), _1);
		Select(_1);
	}

	public void UpdateMonth(int _1, int _1, int _1, Action<int> _1)
	{
		m_showType = 2;
		m_eventOnSelect = _1;
		m_param = _1;
		m_text.text = string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), _1) + "-" + string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), _1);
		Select(_1);
	}

	public void UpdateType(int _1, uint _1, Action<int> _1)
	{
		m_showType = 3;
		m_eventOnSelect = _1;
		m_param = _1;
		SelectType(_1);
	}

	private void Select(int _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 == m_param) ? "Select" : "Unselect");
	}

	private void SelectType(uint _1)
	{
		bool flag = (_1 & (uint)(1 << m_param)) != 0;
		m_stateCtrl.SetToUIStateExtra(flag ? "Select" : "Unselect");
	}

	private void OnBtnClick()
	{
		bool flag = m_stateCtrl.CheckCurrentUIState("Select");
		m_stateCtrl.SetToUIStateExtra((flag && m_showType == 3) ? "Unselect" : "Select");
		if (m_eventOnSelect != null)
		{
			m_eventOnSelect(m_param);
		}
	}
}
