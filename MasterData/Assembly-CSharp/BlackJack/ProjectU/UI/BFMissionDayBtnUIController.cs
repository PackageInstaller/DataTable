using System;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFMissionDayBtnUIController : MonoBehaviour
{
	private int m_index;

	public CommonUIStateController m_stateCtrl;

	public Transform m_redMark;

	private event Action<int> m_eventOnClick;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_redMark = transform.Find("RedMark");
		GetComponent<Button>().onClick.AddListener(OnBtnClick);
	}

	public void UpdateInfo(int _1, Action<int> _1)
	{
		m_index = _1;
		m_eventOnClick = _1;
	}

	public void UpdateState(bool _1, bool _1)
	{
		OperateBackFlowUtil.GetBackFlowActivityBase()?._0024tce();
		bool flag = OperateBackFlowUtil.GetMissionDay() > m_index;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (_1)
		{
			text = "Select";
		}
		else
		{
			text = (flag ? "Unselect" : "Lock");
		}
		stateCtrl.SetToUIStateExtra(text, true, false);
		m_redMark.SetActiveSafely(_1);
	}

	private void OnBtnClick()
	{
		if (m_eventOnClick != null)
		{
			m_eventOnClick(m_index);
		}
	}
}
