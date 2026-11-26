using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class UICellInputHandler : MonoBehaviour
{
	[SerializeField]
	private LSelectable m_selectable;

	[SerializeField]
	private UIInputActionBinding m_inputActionBinding;

	[SerializeField]
	private UINavigationBinding m_navigationBinding;

	private bool m_isWaitForStateChange;

	private void OnEnable()
	{
		if (((bool)m_inputActionBinding || (bool)m_navigationBinding) && (bool)m_selectable)
		{
			m_selectable.onSelected.AddListener(OnSelected);
			m_selectable.onDeselected.AddListener(OnDeselected);
		}
		SetInputNavEnabled(isEnabled: false);
	}

	private void OnDisable()
	{
		if ((bool)m_selectable)
		{
			m_selectable.onSelected.RemoveListener(OnSelected);
			m_selectable.onDeselected.RemoveListener(OnDeselected);
		}
		AddOrRemoveOnPreStateChange(isAdd: false);
		AddOrRemoveOnPostStateChange(isAdd: false);
	}

	private void OnSelected()
	{
		SetInputNavEnabled(isEnabled: true);
		AddOrRemoveOnPreStateChange(isAdd: true);
	}

	private void OnDeselected()
	{
		if (m_isWaitForStateChange)
		{
			AddOrRemoveOnPostStateChange(isAdd: true);
			return;
		}
		AddOrRemoveOnPreStateChange(isAdd: false);
		SetInputNavEnabled(isEnabled: false);
	}

	private void SetInputNavEnabled(bool isEnabled)
	{
		if ((bool)m_inputActionBinding)
		{
			m_inputActionBinding.enabled = isEnabled;
		}
		if ((bool)m_navigationBinding)
		{
			m_navigationBinding.enabled = isEnabled;
		}
	}

	private void AddOrRemoveOnPreStateChange(bool isAdd)
	{
		if (isAdd)
		{
			UIPageAreaStateMachine.instance.OnPreStateChange -= OnPreStateChange;
			UIPageAreaStateMachine.instance.OnPreStateChange += OnPreStateChange;
		}
		else
		{
			UIPageAreaStateMachine.instance.OnPreStateChange -= OnPreStateChange;
		}
	}

	private void AddOrRemoveOnPostStateChange(bool isAdd)
	{
		if (isAdd)
		{
			UIPageAreaStateMachine.instance.OnPostStateChange -= OnPostStateChange;
			UIPageAreaStateMachine.instance.OnPostStateChange += OnPostStateChange;
		}
		else
		{
			UIPageAreaStateMachine.instance.OnPostStateChange -= OnPostStateChange;
		}
	}

	private void OnPreStateChange(TransitionReason reason)
	{
		AddOrRemoveOnPreStateChange(isAdd: false);
		m_isWaitForStateChange = true;
	}

	private void OnPostStateChange(TransitionReason reason)
	{
		m_isWaitForStateChange = false;
		AddOrRemoveOnPostStateChange(isAdd: false);
		if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == m_selectable.gameObject)
		{
			AddOrRemoveOnPreStateChange(isAdd: true);
		}
		else if (!(UIPageAreaStateMachine.instance.IsBindingInCurrentArea(m_navigationBinding) | UIPageAreaStateMachine.instance.IsBindingInCurrentArea(m_inputActionBinding)))
		{
			SetInputNavEnabled(isEnabled: false);
		}
	}
}
