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

	public void UpdateInfo(int p1, Action<int> p2)
	{
		m_index = p1;
		m_eventOnClick = p2;
	}

	public void UpdateState(bool p1, bool p2)
	{
		OperateBackFlowUtil.GetBackFlowActivityBase()?._0024uJe();
		bool flag = OperateBackFlowUtil.GetMissionDay() > m_index;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p3;
		if (p1)
		{
			p3 = "Select";
		}
		else
		{
			p3 = (flag ? "Unselect" : "Lock");
		}
		stateCtrl.SetToUIStateExtra(p3, p2: true, p3: false);
		m_redMark.SetActiveSafely(p2);
	}

	private void OnBtnClick()
	{
		if (m_eventOnClick != null)
		{
			m_eventOnClick(m_index);
		}
	}
}
