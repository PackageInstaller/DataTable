using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATNewBtnUIController : MonoBehaviour
{
	public CommonUIStateController m_statePosCtrl;

	public CommonUIStateController m_stateSizeCtrl;

	public Text m_titleTxt;

	public GameObject m_redMark;

	public ulong ActivityInstanceId { get; private set; }

	private void Awake()
	{
		m_statePosCtrl = transform.GetComponent<CommonUIStateController>();
		m_stateSizeCtrl = transform.Find("Detail").GetComponent<CommonUIStateController>();
		m_titleTxt = transform.Find("Detail/Text").GetComponent<Text>();
		m_redMark = transform.Find("Detail/RedMark").gameObject;
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		ActivityInstanceId = _1?._0024PIe() ?? 0;
		m_redMark.SetActiveSafely(OperateActivityUIUtil.HaveRedPoint(_1));
		OPATNewBtnBGUIController.UpdateStateCtrls(m_statePosCtrl, m_stateSizeCtrl, transform.GetSiblingIndex());
		OPATNewBtnBGUIController.UpdateTitle(m_titleTxt, _1);
	}

	public void UpdateSelect(ILBOperationalActivityBase _1)
	{
		bool active = _1 != null && _1._0024PIe() == ActivityInstanceId;
		m_stateSizeCtrl.gameObject.SetActive(active);
	}
}
