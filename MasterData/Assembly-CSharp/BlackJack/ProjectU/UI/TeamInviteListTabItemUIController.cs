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

	protected override void OnViewChanged(bool _1, bool _1)
	{
		EState eState = (_1 ? EState.Disable : ((!_1) ? EState.Off : EState.On));
		string stateName = GetStateName(eState);
		m_mainStateCtrl.SetToUIStateExtra(stateName, false, false);
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.On => "On", 
			EState.Off => "Off", 
			EState.Disable => "Disable", 
			_ => string.Empty, 
		};
	}
}
