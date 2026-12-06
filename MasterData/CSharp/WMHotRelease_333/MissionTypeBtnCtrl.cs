using UnityEngine;
using UnityEngine.UI;

public class MissionTypeBtnCtrl : HotBehaviour
{
	public Toggle BtnToggle;

	public Empty4Raycast BtnTexture;

	private bool _isOn;

	private string _selectBtnImageName;

	private string _deselectBtnImageName;

	private CallBackBool _onChange;

	private GameObject _unSelect;

	private GameObject _select;

	private void Awake()
	{
		_unSelect = BtnToggle.transform.FindChildRecursive("unselect").gameObject;
		_select = BtnToggle.transform.FindChildRecursive("select").gameObject;
		BtnToggle.onValueChanged.AddListener(OnValueChange);
	}

	private void OnDestroy()
	{
		BtnToggle.onValueChanged.RemoveAllListeners();
	}

	public void Init(CallBackBool onChange)
	{
		_onChange = onChange;
	}

	public void OnValueChange(bool isOn)
	{
		_unSelect.SetActive(!isOn);
		_select.SetActive(isOn);
		if (isOn)
		{
			BtnTexture.raycastTarget = false;
		}
		else
		{
			BtnTexture.raycastTarget = true;
		}
		if (_onChange != null)
		{
			_onChange(isOn);
		}
	}
}
