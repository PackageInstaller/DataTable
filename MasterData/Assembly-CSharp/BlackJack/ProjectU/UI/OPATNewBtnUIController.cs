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

	public void UpdateInfo(ILBOperationalActivityBase p1)
	{
		ActivityInstanceId = p1?._0024Eke() ?? 0;
		m_redMark.SetActiveSafely(OperateActivityUIUtil.HaveRedPoint(p1));
		OPATNewBtnBGUIController.UpdateStateCtrls(m_statePosCtrl, m_stateSizeCtrl, transform.GetSiblingIndex());
		OPATNewBtnBGUIController.UpdateTitle(m_titleTxt, p1);
	}

	public void UpdateSelect(ILBOperationalActivityBase p1)
	{
		bool active = p1 != null && p1._0024Eke() == ActivityInstanceId;
		m_stateSizeCtrl.gameObject.SetActive(active);
	}
}
