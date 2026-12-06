using UnityEngine;

[RequireComponent(typeof(UIInput))]
public class UIInputPlaceholder : MonoBehaviour
{
	public GameObject Placeholder;

	private UIInput _input;

	private EventDelegate _change;

	private void OnEnable()
	{
		_change = new EventDelegate(OnInputChange);
		_input = GetComponent<UIInput>();
		_input.onChange.Add(_change);
		_change.Execute();
	}

	private void OnDisable()
	{
		if (_input != null)
		{
			_input.onChange.Remove(_change);
		}
		_input = null;
		_change = null;
	}

	private void OnInputChange()
	{
		if (Placeholder != null && _input != null)
		{
			Placeholder.SetActive(string.IsNullOrEmpty(_input.value) && !_input.isSelected);
		}
	}
}
