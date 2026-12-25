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

	public void UpdateYear(int p1, int p2, Action<int> p3)
	{
		m_showType = 1;
		m_eventOnSelect = p3;
		m_param = p1;
		m_text.text = string.Format(StringTableId.StringTableId_XFormat_X_Year.GetString(), p1);
		Select(p2);
	}

	public void UpdateMonth(int p1, int p2, int p3, Action<int> p4)
	{
		m_showType = 2;
		m_eventOnSelect = p4;
		m_param = p2;
		m_text.text = string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), p1) + "-" + string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), p2);
		Select(p3);
	}

	public void UpdateType(int p1, uint p2, Action<int> p3)
	{
		m_showType = 3;
		m_eventOnSelect = p3;
		m_param = p1;
		SelectType(p2);
	}

	private void Select(int p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 == m_param) ? "Select" : "Unselect");
	}

	private void SelectType(uint p1)
	{
		bool flag = (p1 & (uint)(1 << m_param)) != 0;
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
