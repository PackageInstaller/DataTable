using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamInviteListTabItemUIController : LockableToggleUIController
{
	public enum EState
	{
		On,
		Off,
		Disable
	}

	private CommonUIStateController m_mainStateCtrl;

	private Button m_btn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_btn = gameObject.GetComponent<Button>();
		m_btn.onClick.AddListener(OnClicked);
	}

	public virtual void UpdateView()
	{
		isLocked = false;
	}

	protected override void OnViewChanged(bool p1, bool p2)
	{
		EState p3 = (p2 ? EState.Disable : ((!p1) ? EState.Off : EState.On));
		string stateName = GetStateName(p3);
		m_mainStateCtrl.SetToUIStateExtra(stateName, p2: false, p3: false);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.On => "On", 
			EState.Off => "Off", 
			EState.Disable => "Disable", 
			_ => string.Empty, 
		};
	}
}
