using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonStateToggleUIController : ToggleUIController
{
	private CommonUIStateController m_stateCtrl;

	private Button m_btn;

	[SerializeField]
	private string m_onStateName;

	[SerializeField]
	private string m_offStateName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<Button>();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void Initlize()
	{
		base.Initlize(typeof(CommonStateToggleUIController).Name, p2: true);
	}

	protected override void OnToggleViewChanged(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? m_onStateName : m_offStateName);
	}
}
